using LoLCoach.RiotApi.Client;
using LoLCoach.RiotApi.Client.Models;
using LoLCoach.Summoner.Application.Commands;
using LoLCoach.Summoner.Application.DTOs;
using LoLCoach.Summoner.Application.Helpers;
using LoLCoach.Summoner.Application.Queries;
using LoLCoach.Summoner.Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LoLCoach.Summoner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummonerController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IRiotApiClient _riotApiClient;
    private readonly IMatchRepository _matchRepository;
    private readonly ILogger<SummonerController> _logger;

    public SummonerController(IMediator mediator, IRiotApiClient riotApiClient, IMatchRepository matchRepository, ILogger<SummonerController> logger)
    {
        _mediator = mediator;
        _riotApiClient = riotApiClient;
        _matchRepository = matchRepository;
        _logger = logger;
    }

    /// <summary>
    /// Analyzes a summoner's profile and recent matches
    /// </summary>
    /// <param name="region">Region code (e.g., br1, na1, euw1)</param>
    /// <param name="summonerName">Summoner name</param>
    /// <param name="matchCount">Number of recent matches to analyze (1-50)</param>
    /// <returns>Summoner profile with statistics</returns>
    [HttpGet("{region}/{gameName}/{tagLine}")]
    [ProducesResponseType(typeof(SummonerProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummonerProfile(
        string region,
        string gameName,
        string tagLine,
        [FromQuery] int matchCount = 20,
        [FromQuery] bool forceRefresh = false)
    {
        var command = new AnalyzeSummonerCommand
        {
            GameName = gameName,
            TagLine = tagLine,
            Region = region,
            MatchCount = matchCount,
            ForceRefresh = forceRefresh
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            _logger.LogWarning(
                "Failed to analyze summoner {SummonerName}: {Error}",
                gameName,
                result.Error);

            return result.Error switch
            {
                "Account not found" => NotFound(new { error = result.Error }),
                "Summoner not found" => NotFound(new { error = result.Error }),
                _ when result.Error!.Contains("Rate limit") => StatusCode(429, new { error = result.Error }),
                _ => BadRequest(new { error = result.Error })
            };
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Gets a summoner profile by PUUID (from cache/database)
    /// </summary>
    /// <param name="puuid">Summoner PUUID</param>
    /// <param name="matchCount">Number of matches to return</param>
    [HttpGet("by-puuid/{puuid}")]
    [ProducesResponseType(typeof(SummonerProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSummonerByPuuid(
        string puuid,
        [FromQuery] int matchCount = 20)
    {
        var query = new GetSummonerProfileQuery
        {
            Puuid = puuid,
            MatchCount = matchCount
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return NotFound(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Gets the match timeline for a specific match
    /// </summary>
    /// <param name="matchId">The ID of the match</param>
    /// <param name="region">The region of the match (optional, will be resolved from match data)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Match timeline data</returns>
    [HttpGet("matches/{matchId}/timeline")]
    [ProducesResponseType(typeof(MatchTimelineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMatchTimeline(string matchId, [FromQuery] string? region = null, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepository.GetByMatchIdAsync(matchId, cancellationToken);
        var resolvedRegion = region ?? match?.Region;
        if (string.IsNullOrWhiteSpace(resolvedRegion))
        {
            return NotFound(new { error = "Match region not found" });
        }

        var matchData = await _riotApiClient.GetMatchByIdAsync(matchId, resolvedRegion, cancellationToken);
        var timeline = await _riotApiClient.GetMatchTimelineByIdAsync(matchId, resolvedRegion, cancellationToken);
        if (matchData == null || timeline == null)
        {
            return NotFound(new { error = "Timeline not found" });
        }

        var points = timeline.Info.Frames
            .Select(frame => BuildTimelinePoint(matchData, frame))
            .OrderBy(x => x.Minute)
            .ToList();

        return Ok(new MatchTimelineDto
        {
            MatchId = matchId,
            QueueType = QueueTypeMapper.DisplayName(QueueTypeMapper.FromQueueId(matchData.Info.QueueId)),
            Points = points
        });
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "Summoner.API",
            timestamp = DateTime.UtcNow
        });
    }

    private static MatchTimelinePointDto BuildTimelinePoint(MatchDto match, MatchTimelineFrameDto frame)
    {
        var participantsById = match.Info.Participants.ToDictionary(x => x.ParticipantId);
        var blueParticipants = participantsById.Values.Where(x => x.TeamId == 100).ToList();
        var redParticipants = participantsById.Values.Where(x => x.TeamId == 200).ToList();

        return new MatchTimelinePointDto
        {
            Minute = (int)Math.Round(frame.Timestamp / 60000d),
            TotalGoldDiff = SumGold(frame, blueParticipants) - SumGold(frame, redParticipants),
            TopGoldDiff = LaneGoldDiff(frame, participantsById, "TOP"),
            JungleGoldDiff = LaneGoldDiff(frame, participantsById, "JUNGLE"),
            MidGoldDiff = LaneGoldDiff(frame, participantsById, "MIDDLE", "MID"),
            BotGoldDiff = LaneGoldDiff(frame, participantsById, "BOTTOM", "BOT"),
            SupportGoldDiff = LaneGoldDiff(frame, participantsById, "UTILITY", "SUPPORT")
        };
    }

    private static int SumGold(MatchTimelineFrameDto frame, List<ParticipantDto> participants)
        => participants.Sum(p => GetGold(frame, p.ParticipantId));

    private static int LaneGoldDiff(MatchTimelineFrameDto frame, Dictionary<int, ParticipantDto> participantsById, params string[] roles)
    {
        var normalizedRoles = roles.Select(r => r.ToUpperInvariant()).ToHashSet();
        var blue = participantsById.Values.FirstOrDefault(p => p.TeamId == 100 && normalizedRoles.Contains((p.TeamPosition ?? string.Empty).ToUpperInvariant()));
        var red = participantsById.Values.FirstOrDefault(p => p.TeamId == 200 && normalizedRoles.Contains((p.TeamPosition ?? string.Empty).ToUpperInvariant()));

        if (blue == null || red == null)
        {
            return 0;
        }

        return GetGold(frame, blue.ParticipantId) - GetGold(frame, red.ParticipantId);
    }

    private static int GetGold(MatchTimelineFrameDto frame, int participantId)
    {
        return frame.ParticipantFrames.TryGetValue(participantId.ToString(), out var data)
            ? data.TotalGold
            : 0;
    }
}
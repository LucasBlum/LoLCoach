using AutoMapper;
using LoLCoach.SharedKernel.Results;
using LoLCoach.Summoner.Application.DTOs;
using LoLCoach.Summoner.Application.Helpers;
using LoLCoach.Summoner.Application.Interfaces;
using LoLCoach.Summoner.Application.Queries;
using LoLCoach.Summoner.Domain.Aggregates;
using LoLCoach.Summoner.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LoLCoach.Summoner.Application.Handlers;

public class GetSummonerProfileQueryHandler : IRequestHandler<GetSummonerProfileQuery, Result<SummonerProfileDto>>
{
    private readonly ISummonerRepository _summonerRepository;
    private readonly ISummonerRankSnapshotRepository _rankSnapshotRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;
    private readonly ILogger<GetSummonerProfileQueryHandler> _logger;

    public GetSummonerProfileQueryHandler(
        ISummonerRepository summonerRepository,
        ISummonerRankSnapshotRepository rankSnapshotRepository,
        IMatchRepository matchRepository,
        ICacheService cacheService,
        IMapper mapper,
        ILogger<GetSummonerProfileQueryHandler> logger)
    {
        _summonerRepository = summonerRepository;
        _rankSnapshotRepository = rankSnapshotRepository;
        _matchRepository = matchRepository;
        _cacheService = cacheService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<SummonerProfileDto>> Handle(
        GetSummonerProfileQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var cacheKey = $"summoner:puuid:{request.Puuid}";
            var cachedProfile = await _cacheService.GetAsync<SummonerProfileDto>(cacheKey, cancellationToken);

            if (cachedProfile != null)
            {
                _logger.LogInformation("Cache hit for summoner PUUID {Puuid}", request.Puuid);
                return Result.Success(cachedProfile);
            }

            var summoner = await _summonerRepository.GetByPuuidAsync(request.Puuid, cancellationToken);
            if (summoner == null)
            {
                _logger.LogWarning("Summoner with PUUID {Puuid} not found", request.Puuid);
                return Result.Failure<SummonerProfileDto>("Summoner not found");
            }

            var matches = await _matchRepository.GetBySummonerPuuidAsync(request.Puuid, request.MatchCount, cancellationToken);
            var participants = matches
                .SelectMany(m => m.Participants)
                .Where(p => p.Puuid == request.Puuid)
                .ToList();

            var profile = SummonerProfile.Create(summoner, participants, matches);
            var playerLookup = (await _summonerRepository.GetByPuuidsAsync(matches.SelectMany(m => m.Participants).Select(p => p.Puuid), cancellationToken))
                .ToDictionary(x => x.Puuid, x => (x.Name, x.TagLine));

            var rankedSoloHistory = await BuildRankHistoryAsync(summoner.Id, QueueTypeMapper.RankedSolo, cancellationToken);
            var rankedFlexHistory = await BuildRankHistoryAsync(summoner.Id, QueueTypeMapper.RankedFlex, cancellationToken);

            var profileDto = SummonerProfileDtoBuilder.Build(
                profile,
                _mapper,
                request.Puuid,
                playerLookup,
                rankedSoloHistory.LastOrDefault() is { } solo ? new LeagueEntrySummaryDto { QueueType = solo.QueueType, Tier = solo.Tier, Rank = solo.Rank, LeaguePoints = solo.LeaguePoints } : null,
                rankedFlexHistory.LastOrDefault() is { } flex ? new LeagueEntrySummaryDto { QueueType = flex.QueueType, Tier = flex.Tier, Rank = flex.Rank, LeaguePoints = flex.LeaguePoints } : null,
                rankedSoloHistory,
                rankedFlexHistory);

            await _cacheService.SetAsync(cacheKey, profileDto, TimeSpan.FromMinutes(15), cancellationToken);

            return Result.Success(profileDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting summoner profile for PUUID {Puuid}", request.Puuid);
            return Result.Failure<SummonerProfileDto>($"An error occurred: {ex.Message}");
        }
    }

    private async Task<List<RankHistoryPointDto>> BuildRankHistoryAsync(Guid summonerId, string queueType, CancellationToken cancellationToken)
    {
        var snapshots = await _rankSnapshotRepository.GetRecentBySummonerAsync(summonerId, queueType, 20, cancellationToken);
        return snapshots
            .OrderBy(x => x.RecordedAt)
            .Select(x => new RankHistoryPointDto
            {
                QueueType = x.QueueType,
                Tier = x.Tier,
                Rank = x.Rank,
                LeaguePoints = x.LeaguePoints,
                RecordedAt = x.RecordedAt,
                EloScore = ConvertRankToScore(x.Tier, x.Rank, x.LeaguePoints)
            })
            .ToList();
    }

    private static int ConvertRankToScore(string tier, string rank, int lp)
    {
        var tierBase = tier.ToUpperInvariant() switch
        {
            "IRON" => 0,
            "BRONZE" => 400,
            "SILVER" => 800,
            "GOLD" => 1200,
            "PLATINUM" => 1600,
            "EMERALD" => 2000,
            "DIAMOND" => 2400,
            "MASTER" => 2800,
            "GRANDMASTER" => 3200,
            "CHALLENGER" => 3600,
            _ => 0
        };

        var rankOffset = rank.ToUpperInvariant() switch
        {
            "IV" => 0,
            "III" => 100,
            "II" => 200,
            "I" => 300,
            _ => 0
        };

        return tierBase + rankOffset + lp;
    }
}
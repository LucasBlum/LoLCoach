using AutoMapper;
using LoLCoach.EventBus;
using LoLCoach.RiotApi.Client;
using LoLCoach.RiotApi.Client.Exceptions;
using LoLCoach.RiotApi.Client.Models;
using LoLCoach.SharedKernel.Results;
using LoLCoach.Summoner.Application.Commands;
using LoLCoach.Summoner.Application.DTOs;
using LoLCoach.Summoner.Application.Helpers;
using LoLCoach.Summoner.Application.Interfaces;
using LoLCoach.Summoner.Domain.Aggregates;
using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.Events;
using LoLCoach.Summoner.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace LoLCoach.Summoner.Application.Handlers;

public class AnalyzeSummonerCommandHandler : IRequestHandler<AnalyzeSummonerCommand, Result<SummonerProfileDto>>
{
    private readonly ISummonerRepository _summonerRepository;
    private readonly ISummonerRankSnapshotRepository _rankSnapshotRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IRiotApiClient _riotApiClient;
    private readonly ISummonerDiscoveryQueue _discoveryQueue;
    private readonly ICacheService _cacheService;
    private readonly IEventBus _eventBus;
    private readonly IMapper _mapper;
    private readonly ILogger<AnalyzeSummonerCommandHandler> _logger;

    public AnalyzeSummonerCommandHandler(
        ISummonerRepository summonerRepository,
        ISummonerRankSnapshotRepository rankSnapshotRepository,
        IMatchRepository matchRepository,
        IRiotApiClient riotApiClient,
        ISummonerDiscoveryQueue discoveryQueue,
        ICacheService cacheService,
        IEventBus eventBus,
        IMapper mapper,
        ILogger<AnalyzeSummonerCommandHandler> logger)
    {
        _summonerRepository = summonerRepository;
        _rankSnapshotRepository = rankSnapshotRepository;
        _matchRepository = matchRepository;
        _riotApiClient = riotApiClient;
        _discoveryQueue = discoveryQueue;
        _cacheService = cacheService;
        _eventBus = eventBus;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<SummonerProfileDto>> Handle(
        AnalyzeSummonerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var cacheKey = $"summoner:{request.Region}:{request.GameName.ToLower()}#{request.TagLine.ToLower()}";
            if (!request.ForceRefresh)
            {
                var cachedProfile = await _cacheService.GetAsync<SummonerProfileDto>(cacheKey, cancellationToken);
                if (cachedProfile != null)
                {
                    _logger.LogInformation("Cache hit for summoner {Name}#{Tagline} in region {Region}", request.GameName, request.TagLine, request.Region);
                    return Result.Success(cachedProfile);
                }

                var dbSummoner = await _summonerRepository.GetByRiotIdAsync(request.GameName, request.TagLine, request.Region, cancellationToken);
                if (dbSummoner != null)
                {
                    var dbMatches = await _matchRepository.GetBySummonerPuuidAsync(dbSummoner.Puuid, request.MatchCount, cancellationToken);
                    if (dbMatches.Count > 0)
                    {
                        return Result.Success(await BuildProfileDtoAsync(dbSummoner, dbMatches, cacheKey, cancellationToken));
                    }
                }
            }

            _logger.LogInformation("Fetching summoner {Name}#{Tagline} from Riot API in region {Region}", request.GameName, request.TagLine, request.Region);

            var accountData = await _riotApiClient.GetAccountByRiotIdAsync(request.GameName, request.TagLine, request.Region, cancellationToken);
            if (accountData == null) return Result.Failure<SummonerProfileDto>("Account not found");

            var summonerData = await _riotApiClient.GetSummonerByPuuidAsync(accountData.Puuid, request.Region, cancellationToken);
            if (summonerData == null)
            {
                _logger.LogWarning("Summoner {Name}#{Tagline} not found in region {Region}", request.GameName, request.TagLine, request.Region);
                return Result.Failure<SummonerProfileDto>("Summoner not found");
            }

            var leagueEntries = await _riotApiClient.GetLeagueEntriesByPuuidAsync(accountData.Puuid, request.Region, cancellationToken);
            var resolvedName = ResolveSummonerName(accountData.GameName, summonerData.Name, summonerData.Puuid);

            var summoner = await _summonerRepository.GetByPuuidAsync(summonerData.Puuid, cancellationToken)
                ?? Domain.Entities.Summoner.Create(
                    summonerData.Puuid,
                    resolvedName,
                    accountData.TagLine,
                    request.Region,
                    summonerData.SummonerLevel,
                    summonerData.ProfileIconId);

            summoner.UpdateProfile(resolvedName, accountData.TagLine, summonerData.SummonerLevel, summonerData.ProfileIconId);

            var matchIds = await _riotApiClient.GetMatchIdsByPuuidAsync(
                summonerData.Puuid,
                request.Region,
                request.MatchCount,
                cancellationToken);

            var matches = new List<Match>();
            var participants = new List<MatchParticipant>();

            foreach (var matchId in matchIds.Take(request.MatchCount))
            {
                var match = await _matchRepository.GetByMatchIdAsync(matchId, cancellationToken);

                if (match == null)
                {
                    var matchData = await _riotApiClient.GetMatchByIdAsync(matchId, request.Region, cancellationToken);

                    if (matchData == null)
                    {
                        _logger.LogWarning("Match {MatchId} not found", matchId);
                        continue;
                    }

                    match = Match.Create(
                        matchData.Metadata.MatchId,
                        request.Region,
                        DateTimeOffset.FromUnixTimeMilliseconds(matchData.Info.GameCreation).UtcDateTime,
                        matchData.Info.GameDuration,
                        matchData.Info.GameMode,
                        matchData.Info.QueueId,
                        QueueTypeMapper.FromQueueId(matchData.Info.QueueId),
                        matchData.Info.GameVersion);

                    foreach (var participantData in matchData.Info.Participants)
                    {
                        var items = new[]
                        {
                            participantData.Item0, participantData.Item1, participantData.Item2,
                            participantData.Item3, participantData.Item4, participantData.Item5,
                            participantData.Item6
                        };

                        var participant = MatchParticipant.Create(
                            match.Id,
                            participantData.Puuid,
                            participantData.ChampionId,
                            participantData.ChampionName,
                            participantData.TeamPosition,
                            participantData.Kills,
                            participantData.Deaths,
                            participantData.Assists,
                            participantData.Win,
                            participantData.TotalMinionsKilled,
                            participantData.NeutralMinionsKilled,
                            JsonSerializer.Serialize(items));

                        match.AddParticipant(participant);
                        await _discoveryQueue.EnqueueAsync(participantData.Puuid, request.Region, $"summoner-search:{request.GameName}#{request.TagLine}", cancellationToken);
                    }

                    await _matchRepository.AddAsync(match, cancellationToken);
                }
                else
                {
                    foreach (var participant in match.Participants)
                    {
                        await _discoveryQueue.EnqueueAsync(participant.Puuid, request.Region, $"summoner-search:{request.GameName}#{request.TagLine}", cancellationToken);
                    }
                }

                matches.Add(match);

                var summonerParticipant = match.Participants.FirstOrDefault(p => p.Puuid == summonerData.Puuid);
                if (summonerParticipant != null)
                {
                    participants.Add(summonerParticipant);
                    summoner.AddMatchParticipant(summonerParticipant);
                }
            }

            var existingSummoner = await _summonerRepository.GetByPuuidAsync(summoner.Puuid, cancellationToken);
            if (existingSummoner == null)
                await _summonerRepository.AddAsync(summoner, cancellationToken);
            else
                await _summonerRepository.UpdateAsync(summoner, cancellationToken);

            await _summonerRepository.SaveChangesAsync(cancellationToken);
            await _matchRepository.SaveChangesAsync(cancellationToken);
            await PersistRankSnapshotsAsync(summoner, leagueEntries, cancellationToken);

            var profile = SummonerProfile.Create(summoner, participants, matches);
            var profileDto = await BuildProfileDtoAsync(summoner, matches, cacheKey, cancellationToken, profile, leagueEntries);

            var integrationEvent = new SummonerProfileAnalyzedEvent
            {
                SummonerId = summoner.Id,
                Puuid = summoner.Puuid,
                Name = summoner.Name,
                Region = request.Region,
                TotalGames = profileDto.Statistics.TotalGames,
                WinRate = profileDto.Statistics.WinRate,
                AnalyzedAt = DateTime.UtcNow
            };

            await _eventBus.PublishAsync(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Successfully analyzed summoner {Name}#{Tagline} with {MatchCount} matches",
                request.GameName,
                request.TagLine,
                matches.Count);

            return Result.Success(profileDto);
        }
        catch (RiotApiException ex) when (ex.StatusCode == 403)
        {
            _logger.LogError(ex, "Riot API key invalid or expired while analyzing summoner {Name}#{Tagline}", request.GameName, request.TagLine);
            return Result.Failure<SummonerProfileDto>("Riot API key inválida ou expirada. Atualize a chave da Riot Developer API.");
        }
        catch (RiotApiException ex) when (ex.StatusCode == 429)
        {
            _logger.LogWarning(ex, "Riot API rate limit reached while analyzing summoner {Name}#{Tagline}", request.GameName, request.TagLine);
            return Result.Failure<SummonerProfileDto>("Rate limit da Riot API atingido. Tente novamente em instantes.");
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Riot API key is not configured"))
        {
            _logger.LogError(ex, "Riot API key is not configured while analyzing summoner {Name}#{Tagline}", request.GameName, request.TagLine);
            return Result.Failure<SummonerProfileDto>("Riot API key não configurada no ambiente atual.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing summoner {Name}#{Tagline} in region {Region}", request.GameName, request.TagLine, request.Region);
            return Result.Failure<SummonerProfileDto>($"An error occurred while analyzing the summoner: {ex.Message}");
        }
    }

    private async Task<SummonerProfileDto> BuildProfileDtoAsync(
        Domain.Entities.Summoner summoner,
        List<Match> matches,
        string cacheKey,
        CancellationToken cancellationToken,
        SummonerProfile? prebuiltProfile = null,
        List<LeagueEntryDto>? leagueEntries = null)
    {
        var participants = matches.SelectMany(m => m.Participants).Where(p => p.Puuid == summoner.Puuid).ToList();
        var profile = prebuiltProfile ?? SummonerProfile.Create(summoner, participants, matches);
        leagueEntries ??= [];

        var playerLookup = (await _summonerRepository.GetByPuuidsAsync(matches.SelectMany(m => m.Participants).Select(p => p.Puuid), cancellationToken))
            .ToDictionary(x => x.Puuid, x => (x.Name, x.TagLine));

        var rankedSoloHistory = await BuildRankHistoryAsync(summoner.Id, QueueTypeMapper.RankedSolo, cancellationToken);
        var rankedFlexHistory = await BuildRankHistoryAsync(summoner.Id, QueueTypeMapper.RankedFlex, cancellationToken);

        var profileDto = SummonerProfileDtoBuilder.Build(
            profile,
            _mapper,
            summoner.Puuid,
            playerLookup,
            MapLeagueEntry(leagueEntries.FirstOrDefault(x => x.QueueType == QueueTypeMapper.RankedSolo)),
            MapLeagueEntry(leagueEntries.FirstOrDefault(x => x.QueueType == QueueTypeMapper.RankedFlex)),
            rankedSoloHistory,
            rankedFlexHistory);

        await _cacheService.SetAsync(cacheKey, profileDto, TimeSpan.FromMinutes(15), cancellationToken);
        return profileDto;
    }

    private async Task PersistRankSnapshotsAsync(
        Domain.Entities.Summoner summoner,
        List<LeagueEntryDto> leagueEntries,
        CancellationToken cancellationToken)
    {
        foreach (var entry in leagueEntries.Where(x => x.QueueType is QueueTypeMapper.RankedSolo or QueueTypeMapper.RankedFlex))
        {
            var latest = await _rankSnapshotRepository.GetLatestBySummonerAsync(summoner.Id, entry.QueueType, cancellationToken);
            if (latest != null && latest.Tier == entry.Tier && latest.Rank == entry.Rank && latest.LeaguePoints == entry.LeaguePoints && latest.Wins == entry.Wins && latest.Losses == entry.Losses)
            {
                continue;
            }

            await _rankSnapshotRepository.AddAsync(
                SummonerRankSnapshot.Create(summoner.Id, entry.QueueType, entry.Tier, entry.Rank, entry.LeaguePoints, entry.Wins, entry.Losses),
                cancellationToken);
        }

        await _rankSnapshotRepository.SaveChangesAsync(cancellationToken);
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

    private static LeagueEntrySummaryDto? MapLeagueEntry(LeagueEntryDto? entry)
    {
        if (entry == null) return null;
        return new LeagueEntrySummaryDto
        {
            QueueType = entry.QueueType,
            Tier = entry.Tier,
            Rank = entry.Rank,
            LeaguePoints = entry.LeaguePoints,
            Wins = entry.Wins,
            Losses = entry.Losses
        };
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

    private static string ResolveSummonerName(string accountGameName, string summonerName, string puuid)
    {
        if (!string.IsNullOrWhiteSpace(accountGameName)) return accountGameName;
        if (!string.IsNullOrWhiteSpace(summonerName)) return summonerName;
        return $"summoner-{puuid[..Math.Min(12, puuid.Length)]}";
    }
}
using LoLCoach.DataCollector.Application.Commands;
using LoLCoach.DataCollector.Application.DTOs;
using LoLCoach.DataCollector.Application.Interfaces;
using LoLCoach.EventBus;
using LoLCoach.RiotApi.Client;
using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using DomainSummoner = LoLCoach.Summoner.Domain.Entities.Summoner;

namespace LoLCoach.DataCollector.Application.Handlers;

public class CollectMatchDataCommandHandler : IRequestHandler<CollectMatchDataCommand, int>
{
    private readonly IRiotApiClient _riotApiClient;
    private readonly IEventBus _eventBus;
    private readonly ISummonerDiscoveryQueue _discoveryQueue;
    private readonly ICollectionStateRepository _collectionStateRepository;
    private readonly ISummonerRepository _summonerRepository;
    private readonly ISummonerRankSnapshotRepository _rankSnapshotRepository;
    private readonly ILogger<CollectMatchDataCommandHandler> _logger;

    public CollectMatchDataCommandHandler(
        IRiotApiClient riotApiClient,
        IEventBus eventBus,
        ISummonerDiscoveryQueue discoveryQueue,
        ICollectionStateRepository collectionStateRepository,
        ISummonerRepository summonerRepository,
        ISummonerRankSnapshotRepository rankSnapshotRepository,
        ILogger<CollectMatchDataCommandHandler> logger)
    {
        _riotApiClient = riotApiClient;
        _eventBus = eventBus;
        _discoveryQueue = discoveryQueue;
        _collectionStateRepository = collectionStateRepository;
        _summonerRepository = summonerRepository;
        _rankSnapshotRepository = rankSnapshotRepository;
        _logger = logger;
    }

    public async Task<int> Handle(CollectMatchDataCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting match data collection for {Target} in region {Region}",
            request.Puuid ?? $"{request.GameName}#{request.TagLine}",
            request.Region);

        var matchesCollected = 0;

        try
        {
            var puuid = request.Puuid;
            if (string.IsNullOrWhiteSpace(puuid))
            {
                var account = await _riotApiClient.GetAccountByRiotIdAsync(
                    request.GameName,
                    request.TagLine,
                    request.Region,
                    cancellationToken);

                if (account == null)
                {
                    _logger.LogWarning(
                        "Seed account {GameName}#{TagLine} not found in region {Region}",
                        request.GameName,
                        request.TagLine,
                        request.Region);
                    return 0;
                }

                puuid = account.Puuid;
            }

            await PersistSummonerAsync(puuid, request.Region, cancellationToken);
            await _collectionStateRepository.UpsertSummonerAsync(
                puuid,
                request.Region,
                request.Puuid == null ? $"search:{request.GameName}#{request.TagLine}" : "discovery",
                cancellationToken);

            var matchIds = await _riotApiClient.GetMatchIdsByPuuidAsync(
                puuid,
                request.Region,
                request.MatchLimit,
                cancellationToken);

            foreach (var matchId in matchIds.Take(request.MatchLimit))
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!await _collectionStateRepository.TryMarkMatchProcessedAsync(matchId, request.Region, cancellationToken))
                {
                    _logger.LogDebug("Match {MatchId} already persisted by worker, skipping", matchId);
                    continue;
                }

                var matchData = await _riotApiClient.GetMatchByIdAsync(matchId, request.Region, cancellationToken);
                if (matchData == null)
                {
                    continue;
                }

                await _eventBus.PublishAsync(new MatchDataCollectedEventDto
                {
                    MatchId = matchData.Metadata.MatchId,
                    Region = request.Region,
                    GameVersion = matchData.Info.GameVersion,
                    GameDurationSeconds = matchData.Info.GameDuration,
                    Participants = matchData.Info.Participants.Select(p => new ParticipantDataDto
                    {
                        ChampionId = p.ChampionId,
                        ChampionName = p.ChampionName,
                        Role = p.TeamPosition,
                        Win = p.Win,
                        TeamId = p.TeamId,
                        Kills = p.Kills,
                        Deaths = p.Deaths,
                        Assists = p.Assists,
                        TotalMinionsKilled = p.TotalMinionsKilled,
                        NeutralMinionsKilled = p.NeutralMinionsKilled,
                        Items = new[] { p.Item0, p.Item1, p.Item2, p.Item3, p.Item4, p.Item5 }
                            .Where(i => i > 0)
                            .ToList()
                    }).ToList()
                }, cancellationToken);

                foreach (var participant in matchData.Info.Participants.Where(p => !string.IsNullOrWhiteSpace(p.Puuid)))
                {
                    await PersistSummonerAsync(participant.Puuid, request.Region, cancellationToken);
                    await _collectionStateRepository.UpsertSummonerAsync(participant.Puuid, request.Region, $"match:{matchId}", cancellationToken);
                    await _discoveryQueue.EnqueueAsync(participant.Puuid, request.Region, $"match:{matchId}", cancellationToken);
                }

                matchesCollected++;
                _logger.LogInformation(
                    "Collected match {MatchId} for {Target} ({Count}/{Total})",
                    matchId,
                    request.Puuid ?? $"{request.GameName}#{request.TagLine}",
                    matchesCollected,
                    request.MatchLimit);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Collection canceled for {Target} in region {Region}",
                request.Puuid ?? $"{request.GameName}#{request.TagLine}",
                request.Region);
            return matchesCollected;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error collecting match data for {Target} in region {Region}",
                request.Puuid ?? $"{request.GameName}#{request.TagLine}",
                request.Region);
            throw;
        }

        _logger.LogInformation(
            "Collection completed for {Target}. Total matches: {Count}",
            request.Puuid ?? $"{request.GameName}#{request.TagLine}",
            matchesCollected);
        return matchesCollected;
    }

    private async Task PersistSummonerAsync(string puuid, string region, CancellationToken cancellationToken)
    {
        var summonerData = await _riotApiClient.GetSummonerByPuuidAsync(puuid, region, cancellationToken);
        if (summonerData == null)
        {
            return;
        }

        var accountData = await _riotApiClient.GetAccountByPuuidAsync(puuid, region, cancellationToken);
        var leagueEntries = await _riotApiClient.GetLeagueEntriesBySummonerIdAsync(summonerData.Id, region, cancellationToken);
        var resolvedName = ResolveSummonerName(accountData?.GameName, summonerData.Name, puuid);
        var resolvedTagLine = accountData?.TagLine ?? string.Empty;

        var existing = await _summonerRepository.GetByPuuidAsync(puuid, cancellationToken);
        if (existing == null)
        {
            existing = DomainSummoner.Create(
                puuid,
                resolvedName,
                resolvedTagLine,
                region,
                summonerData.SummonerLevel,
                summonerData.ProfileIconId);
            await _summonerRepository.AddAsync(existing, cancellationToken);
        }
        else
        {
            existing.UpdateProfile(resolvedName, resolvedTagLine, summonerData.SummonerLevel, summonerData.ProfileIconId);
            await _summonerRepository.UpdateAsync(existing, cancellationToken);
        }

        await _summonerRepository.SaveChangesAsync(cancellationToken);
        await PersistRankSnapshotsAsync(existing, leagueEntries, cancellationToken);
    }

    private async Task PersistRankSnapshotsAsync(DomainSummoner summoner, List<LoLCoach.RiotApi.Client.Models.LeagueEntryDto> leagueEntries, CancellationToken cancellationToken)
    {
        foreach (var entry in leagueEntries.Where(x => x.QueueType is "RANKED_SOLO_5x5" or "RANKED_FLEX_SR"))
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

    private static string ResolveSummonerName(string? accountGameName, string? summonerName, string puuid)
    {
        if (!string.IsNullOrWhiteSpace(accountGameName)) return accountGameName;
        if (!string.IsNullOrWhiteSpace(summonerName)) return summonerName;
        return $"summoner-{puuid[..Math.Min(12, puuid.Length)]}";
    }
}
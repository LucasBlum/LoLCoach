using LoLCoach.Analytics.Domain.Entities;
using LoLCoach.Analytics.Domain.Repositories;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace LoLCoach.Analytics.Application.Consumers;

public class MatchDataCollectedConsumer : IConsumer<DataCollector.Application.DTOs.MatchDataCollectedEventDto>
{
    private readonly IChampionAnalyticsRepository _repository;
    private readonly IMatchParticipantStatsRepository _statsRepository;
    private readonly ILogger<MatchDataCollectedConsumer> _logger;
    private const string SummaryPatch = "ALL";

    public MatchDataCollectedConsumer(
        IChampionAnalyticsRepository repository,
        IMatchParticipantStatsRepository statsRepository,
        ILogger<MatchDataCollectedConsumer> logger)
    {
        _repository = repository;
        _statsRepository = statsRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DataCollector.Application.DTOs.MatchDataCollectedEventDto> context)
    {
        var message = context.Message;

        _logger.LogInformation("Processing match data: {MatchId}", message.MatchId);

        if (!await _statsRepository.TryMarkMatchProcessedAsync(message.MatchId, context.CancellationToken))
        {
            _logger.LogInformation("Match {MatchId} already processed, skipping", message.MatchId);
            return;
        }

        var patch = ExtractPatch(message.GameVersion);
        var gameDurationMinutes = message.GameDurationSeconds / 60.0;

        var teamBlue = message.Participants.Where(p => p.TeamId == 100).ToList();
        var teamRed = message.Participants.Where(p => p.TeamId == 200).ToList();

        foreach (var participant in message.Participants)
        {
            await UpsertChampionAnalyticsAsync(participant, message.Region, patch, context.CancellationToken);
            await UpsertChampionAnalyticsAsync(participant, message.Region, SummaryPatch, context.CancellationToken);

            var allyTeam = participant.TeamId == 100 ? teamBlue : teamRed;
            var enemyTeam = participant.TeamId == 100 ? teamRed : teamBlue;

            var stats = MatchParticipantStats.Create(
                matchId: message.MatchId,
                region: message.Region,
                patch: patch,
                gameDurationMinutes: gameDurationMinutes,
                championId: participant.ChampionId,
                championName: participant.ChampionName,
                role: participant.Role,
                win: participant.Win,
                teamId: participant.TeamId,
                allyChampionIds: allyTeam.Select(p => p.ChampionId).ToList(),
                enemyChampionIds: enemyTeam.Select(p => p.ChampionId).ToList(),
                items: participant.Items,
                kills: participant.Kills,
                deaths: participant.Deaths,
                assists: participant.Assists,
                csPerMin: gameDurationMinutes > 0
                    ? (participant.TotalMinionsKilled + participant.NeutralMinionsKilled) / gameDurationMinutes
                    : 0);

            await _statsRepository.AddAsync(stats, context.CancellationToken);
        }

        _logger.LogInformation("Match {MatchId} processed successfully", message.MatchId);
    }

    private async Task UpsertChampionAnalyticsAsync(
        DataCollector.Application.DTOs.ParticipantDataDto participant,
        string region,
        string patch,
        CancellationToken cancellationToken)
    {
        var analytics = await _repository.GetByChampionAsync(
            participant.ChampionId,
            region,
            patch,
            participant.Role,
            cancellationToken);

        if (analytics == null)
        {
            analytics = ChampionAnalytics.Create(
                participant.ChampionId,
                participant.ChampionName,
                region,
                patch,
                participant.Role);

            await _repository.AddAsync(analytics, cancellationToken);
        }

        analytics.UpdateStats(participant.Win ? 1 : 0, 1);
        analytics.IncrementPick();
        analytics.RegisterBuild(participant.Items);
        await _repository.UpdateAsync(analytics, cancellationToken);
    }

    private static string ExtractPatch(string gameVersion)
    {
        var parts = gameVersion.Split('.');
        return parts.Length >= 2 ? $"{parts[0]}.{parts[1]}" : gameVersion;
    }
}
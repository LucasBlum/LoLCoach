namespace LoLCoach.DataCollector.Application.Interfaces;

public interface ICollectionStateRepository
{
    Task<bool> TryMarkMatchProcessedAsync(string matchId, string region, CancellationToken cancellationToken = default);
    Task UpsertSummonerAsync(string puuid, string region, string source, CancellationToken cancellationToken = default);
    Task CleanupWeeklyAsync(CancellationToken cancellationToken = default);
}

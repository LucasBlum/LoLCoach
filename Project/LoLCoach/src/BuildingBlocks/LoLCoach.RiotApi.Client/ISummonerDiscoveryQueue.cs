namespace LoLCoach.RiotApi.Client;

public interface ISummonerDiscoveryQueue
{
    Task EnqueueAsync(string puuid, string region, string source, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SummonerDiscoverySeed>> DequeueBatchAsync(int maxItems, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}

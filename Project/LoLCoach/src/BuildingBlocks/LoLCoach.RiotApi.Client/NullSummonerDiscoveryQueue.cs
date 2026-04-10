namespace LoLCoach.RiotApi.Client;

public sealed class NullSummonerDiscoveryQueue : ISummonerDiscoveryQueue
{
    public Task EnqueueAsync(string puuid, string region, string source, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<IReadOnlyList<SummonerDiscoverySeed>> DequeueBatchAsync(int maxItems, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<SummonerDiscoverySeed>>([]);

    public Task ClearAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

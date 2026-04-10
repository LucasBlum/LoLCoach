using System.Text.Json;
using StackExchange.Redis;

namespace LoLCoach.RiotApi.Client;

public sealed class RedisSummonerDiscoveryQueue : ISummonerDiscoveryQueue
{
    private const string QueueKey = "lolcoach:discovery:queue";
    private const string DedupKey = "lolcoach:discovery:dedup";
    private static readonly TimeSpan DedupTtl = TimeSpan.FromDays(7);

    private readonly IConnectionMultiplexer _connectionMultiplexer;

    public RedisSummonerDiscoveryQueue(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }

    public async Task EnqueueAsync(string puuid, string region, string source, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(puuid) || string.IsNullOrWhiteSpace(region))
        {
            return;
        }

        var db = _connectionMultiplexer.GetDatabase();
        var dedupValue = $"{region}:{puuid}".ToLowerInvariant();
        var added = await db.SetAddAsync(DedupKey, dedupValue);
        await db.KeyExpireAsync(DedupKey, DedupTtl);

        if (!added)
        {
            return;
        }

        var payload = JsonSerializer.Serialize(new SummonerDiscoverySeed
        {
            Puuid = puuid,
            Region = region,
            Source = source,
            EnqueuedAtUtc = DateTime.UtcNow
        });

        await db.ListRightPushAsync(QueueKey, payload);
        await db.KeyExpireAsync(QueueKey, DedupTtl);
    }

    public async Task<IReadOnlyList<SummonerDiscoverySeed>> DequeueBatchAsync(int maxItems, CancellationToken cancellationToken = default)
    {
        var db = _connectionMultiplexer.GetDatabase();
        var items = new List<SummonerDiscoverySeed>();
        var count = Math.Max(1, maxItems);

        for (var i = 0; i < count; i++)
        {
            var value = await db.ListLeftPopAsync(QueueKey);
            if (value.IsNullOrEmpty)
            {
                break;
            }

            var item = JsonSerializer.Deserialize<SummonerDiscoverySeed>(value!);
            if (item != null)
            {
                items.Add(item);
            }
        }

        return items;
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        var db = _connectionMultiplexer.GetDatabase();
        await db.KeyDeleteAsync([QueueKey, DedupKey]);
    }
}

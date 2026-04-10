using StackExchange.Redis;

namespace LoLCoach.RiotApi.Client;

public sealed class RedisRiotApiMaintenanceService : IRiotApiMaintenanceService
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;

    public RedisRiotApiMaintenanceService(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }

    public async Task CleanupWeeklyDataAsync(CancellationToken cancellationToken = default)
    {
        var endpoints = _connectionMultiplexer.GetEndPoints();
        var db = _connectionMultiplexer.GetDatabase();

        foreach (var endpoint in endpoints)
        {
            var server = _connectionMultiplexer.GetServer(endpoint);
            if (!server.IsConnected)
            {
                continue;
            }

            foreach (var key in server.Keys(pattern: "LoLCoach:RiotApi:*").Concat(server.Keys(pattern: "lolcoach:discovery:*")))
            {
                await db.KeyDeleteAsync(key);
            }
        }
    }
}

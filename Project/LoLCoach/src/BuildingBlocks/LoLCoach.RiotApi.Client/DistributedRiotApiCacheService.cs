using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace LoLCoach.RiotApi.Client;

public sealed class DistributedRiotApiCacheService : IRiotApiCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<DistributedRiotApiCacheService> _logger;

    public DistributedRiotApiCacheService(
        IDistributedCache cache,
        ILogger<DistributedRiotApiCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var value = await _cache.GetStringAsync(key, cancellationToken);
            return string.IsNullOrWhiteSpace(value)
                ? null
                : JsonSerializer.Deserialize<T>(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading Riot API cache key {Key}", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var payload = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(
                key,
                payload,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                },
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error writing Riot API cache key {Key}", key);
        }
    }
}

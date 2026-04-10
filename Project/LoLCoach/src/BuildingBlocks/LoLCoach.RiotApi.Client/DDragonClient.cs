using LoLCoach.RiotApi.Client.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client;

public class DDragonClient : IDDragonClient
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly RiotApiSettings _settings;
    private readonly ILogger<DDragonClient> _logger;

    private const string VersionCacheKey = "ddragon:version";
    private static readonly TimeSpan VersionCacheDuration = TimeSpan.FromHours(1);

    public DDragonClient(
        HttpClient httpClient,
        IMemoryCache cache,
        IOptions<RiotApiSettings> settings,
        ILogger<DDragonClient> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<string> GetCurrentVersionAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(VersionCacheKey, out string? cached) && cached != null)
            return cached;

        var url = $"{_settings.DDragonBaseUrl}/api/versions.json";
        var json = await _httpClient.GetStringAsync(url, cancellationToken);
        var versions = JsonSerializer.Deserialize<string[]>(json) ?? [];
        var version = versions[0];

        _cache.Set(VersionCacheKey, version, VersionCacheDuration);
        _logger.LogInformation("DDragon: current version is {Version}", version);
        return version;
    }

    public async Task<Dictionary<int, ChampionStaticData>> GetAllChampionsAsync(CancellationToken cancellationToken = default)
    {
        var version = await GetCurrentVersionAsync(cancellationToken);
        var cacheKey = $"ddragon:champions:{version}";

        if (_cache.TryGetValue(cacheKey, out Dictionary<int, ChampionStaticData>? cached) && cached != null)
            return cached;

        var url = $"{_settings.DDragonBaseUrl}/cdn/{version}/data/pt_BR/champion.json";
        var json = await _httpClient.GetStringAsync(url, cancellationToken);
        var root = JsonSerializer.Deserialize<DDragonChampionRoot>(json);

        var dict = new Dictionary<int, ChampionStaticData>();
        if (root?.Data != null)
        {
            foreach (var (_, data) in root.Data)
            {
                if (int.TryParse(data.Key, out var id))
                {
                    dict[id] = new ChampionStaticData
                    {
                        Id = id,
                        Key = data.Id,
                        Name = data.Name,
                        Version = version
                    };
                }
            }
        }

        _cache.Set(cacheKey, dict, new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });
        _logger.LogInformation("DDragon: cached {Count} champions for version {Version}", dict.Count, version);
        return dict;
    }

    public async Task<Dictionary<int, ItemStaticData>> GetAllItemsAsync(CancellationToken cancellationToken = default)
    {
        var version = await GetCurrentVersionAsync(cancellationToken);
        var cacheKey = $"ddragon:items:{version}";

        if (_cache.TryGetValue(cacheKey, out Dictionary<int, ItemStaticData>? cached) && cached != null)
            return cached;

        var url = $"{_settings.DDragonBaseUrl}/cdn/{version}/data/pt_BR/item.json";
        var json = await _httpClient.GetStringAsync(url, cancellationToken);
        var root = JsonSerializer.Deserialize<DDragonItemRoot>(json);

        var dict = new Dictionary<int, ItemStaticData>();
        if (root?.Data != null)
        {
            foreach (var (key, data) in root.Data)
            {
                if (int.TryParse(key, out var id))
                {
                    dict[id] = new ItemStaticData { Id = id, Name = data.Name };
                }
            }
        }

        _cache.Set(cacheKey, dict, new MemoryCacheEntryOptions { Priority = CacheItemPriority.NeverRemove });
        _logger.LogInformation("DDragon: cached {Count} items for version {Version}", dict.Count, version);
        return dict;
    }

    public async Task<ChampionStaticData?> GetChampionByIdAsync(int championId, CancellationToken cancellationToken = default)
    {
        var champions = await GetAllChampionsAsync(cancellationToken);
        champions.TryGetValue(championId, out var champion);
        return champion;
    }

    public async Task<string> GetChampionNameByIdAsync(int championId, CancellationToken cancellationToken = default)
    {
        var champion = await GetChampionByIdAsync(championId, cancellationToken);
        return champion?.Name ?? $"Champion {championId}";
    }

    public async Task<ItemStaticData?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default)
    {
        var items = await GetAllItemsAsync(cancellationToken);
        items.TryGetValue(itemId, out var item);
        return item;
    }

    public string GetChampionIconUrl(string championKey, string version)
        => $"{_settings.DDragonBaseUrl}/cdn/{version}/img/champion/{championKey}.png";

    public string GetItemIconUrl(int itemId, string version)
        => $"{_settings.DDragonBaseUrl}/cdn/{version}/img/item/{itemId}.png";

    public string GetProfileIconUrl(int iconId, string version)
        => $"{_settings.DDragonBaseUrl}/cdn/{version}/img/profileicon/{iconId}.png";
}

internal class DDragonChampionRoot
{
    [JsonPropertyName("data")]
    public Dictionary<string, DDragonChampionData> Data { get; set; } = new();
}

internal class DDragonChampionData
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

internal class DDragonItemRoot
{
    [JsonPropertyName("data")]
    public Dictionary<string, DDragonItemData> Data { get; set; } = new();
}

internal class DDragonItemData
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

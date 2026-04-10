using LoLCoach.RiotApi.Client.Exceptions;
using LoLCoach.RiotApi.Client.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;
using System.Net;
using System.Text.Json;

namespace LoLCoach.RiotApi.Client
{
    public class RiotApiClient : IRiotApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly RiotApiSettings _settings;
        private readonly ILogger<RiotApiClient> _logger;
        private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;
        private readonly IRiotApiRequestQueue _requestQueue;
        private readonly IRiotApiCacheService _cacheService;

        public RiotApiClient(
            HttpClient httpClient,
            IOptions<RiotApiSettings> settings,
            ILogger<RiotApiClient> logger,
            IRiotApiRequestQueue requestQueue,
            IRiotApiCacheService cacheService)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;
            _requestQueue = requestQueue;
            _cacheService = cacheService;

            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                throw new InvalidOperationException("Riot API key is not configured. Define RiotApi:ApiKey or RiotApi__ApiKey.");
            }

            _retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<RiotApiException>(ex => ex.StatusCode == 429)
                .WaitAndRetryAsync(
                    3,
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            "Retry {RetryCount} after {Delay}s. Reason: {Reason}",
                            retryCount,
                            timespan.TotalSeconds,
                            outcome.Exception?.Message ?? outcome.Result?.ReasonPhrase ?? "Unknown");
                    });
        }

        public async Task<AccountDto?> GetAccountByRiotIdAsync(string gameName, string tagLine, string region, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"account:{region}:{gameName}:{tagLine}");
            var cached = await _cacheService.GetAsync<AccountDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var regionalEndpoint = GetRegionalEndpoint(region);
            var url = $"https://{regionalEndpoint}.api.riotgames.com/riot/account/v1/accounts/by-riot-id/{Uri.EscapeDataString(gameName)}/{Uri.EscapeDataString(tagLine)}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var account = JsonSerializer.Deserialize<AccountDto>(content, JsonOptions());
            if (account != null)
            {
                await _cacheService.SetAsync(cacheKey, account, TimeSpan.FromMinutes(_settings.ProfileCacheMinutes), cancellationToken);
            }
            return account;
        }

        public async Task<AccountDto?> GetAccountByPuuidAsync(string puuid, string region, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"account-puuid:{region}:{puuid}");
            var cached = await _cacheService.GetAsync<AccountDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var regionalEndpoint = GetRegionalEndpoint(region);
            var url = $"https://{regionalEndpoint}.api.riotgames.com/riot/account/v1/accounts/by-puuid/{Uri.EscapeDataString(puuid)}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var account = JsonSerializer.Deserialize<AccountDto>(content, JsonOptions());
            if (account != null)
            {
                await _cacheService.SetAsync(cacheKey, account, TimeSpan.FromMinutes(_settings.ProfileCacheMinutes), cancellationToken);
            }
            return account;
        }

        public async Task<SummonerDto?> GetSummonerByPuuidAsync(string puuid, string platform, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"summoner:{platform}:{puuid}");
            var cached = await _cacheService.GetAsync<SummonerDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var url = $"https://{platform}.api.riotgames.com/lol/summoner/v4/summoners/by-puuid/{puuid}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var summoner = JsonSerializer.Deserialize<SummonerDto>(content, JsonOptions());
            if (summoner != null && !string.IsNullOrEmpty(summoner.Puuid))
            {
                await _cacheService.SetAsync(cacheKey, summoner, TimeSpan.FromMinutes(_settings.ProfileCacheMinutes), cancellationToken);
            }
            return summoner;
        }

        public async Task<List<string>> GetMatchIdsByPuuidAsync(string puuid, string region, int count = 20, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"matchids:{region}:{puuid}:{count}");
            var cached = await _cacheService.GetAsync<List<string>>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var regionalEndpoint = GetRegionalEndpoint(region);
            var url = $"https://{regionalEndpoint}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids?start=0&count={count}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            EnsureSuccessOrThrow(response);

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var matchIds = JsonSerializer.Deserialize<List<string>>(content) ?? [];
            await _cacheService.SetAsync(cacheKey, matchIds, TimeSpan.FromMinutes(_settings.ProfileCacheMinutes), cancellationToken);
            return matchIds;
        }

        public async Task<MatchDto?> GetMatchByIdAsync(string matchId, string region, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"match:{region}:{matchId}");
            var cached = await _cacheService.GetAsync<MatchDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var regionalEndpoint = GetRegionalEndpoint(region);
            var url = $"https://{regionalEndpoint}.api.riotgames.com/lol/match/v5/matches/{matchId}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation("Match {MatchId} not found", matchId);
                return null;
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var match = JsonSerializer.Deserialize<MatchDto>(content, JsonOptions());
            if (match != null)
            {
                await _cacheService.SetAsync(cacheKey, match, TimeSpan.FromDays(_settings.ImmutableCacheDays), cancellationToken);
            }
            return match;
        }

        public async Task<MatchTimelineResponseDto?> GetMatchTimelineByIdAsync(string matchId, string region, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"timeline:{region}:{matchId}");
            var cached = await _cacheService.GetAsync<MatchTimelineResponseDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var regionalEndpoint = GetRegionalEndpoint(region);
            var url = $"https://{regionalEndpoint}.api.riotgames.com/lol/match/v5/matches/{matchId}/timeline";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation("Timeline for match {MatchId} not found", matchId);
                return null;
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var timeline = JsonSerializer.Deserialize<MatchTimelineResponseDto>(content, JsonOptions());
            if (timeline != null)
            {
                await _cacheService.SetAsync(cacheKey, timeline, TimeSpan.FromDays(_settings.ImmutableCacheDays), cancellationToken);
            }
            return timeline;
        }

        public async Task<SpectatorDto?> GetActiveGameAsync(string puuid, string region, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"spectator:{region}:{puuid}");
            var cached = await _cacheService.GetAsync<SpectatorDto>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var url = $"https://{region}.api.riotgames.com/lol/spectator/v5/active-games/by-summoner/{puuid}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation("No active game for PUUID {Puuid}", puuid);
                return null;
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var activeGame = JsonSerializer.Deserialize<SpectatorDto>(content, JsonOptions());
            if (activeGame != null)
            {
                await _cacheService.SetAsync(cacheKey, activeGame, TimeSpan.FromSeconds(_settings.SpectatorCacheSeconds), cancellationToken);
            }
            return activeGame;
        }

        public async Task<List<LeagueEntryDto>> GetLeagueEntriesBySummonerIdAsync(string encryptedSummonerId, string platform, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(encryptedSummonerId))
            {
                _logger.LogError("GetLeagueEntriesBySummonerIdAsync called with empty summonerId for platform {Platform}", platform);
                return [];
            }

            var cacheKey = CacheKey($"league:{platform}:{encryptedSummonerId}");
            var cached = await _cacheService.GetAsync<List<LeagueEntryDto>>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var url = $"https://{platform}.api.riotgames.com/lol/league/v4/entries/by-summoner/{encryptedSummonerId}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return [];
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var entries = JsonSerializer.Deserialize<List<LeagueEntryDto>>(content, JsonOptions()) ?? [];
            await _cacheService.SetAsync(cacheKey, entries, TimeSpan.FromMinutes(_settings.RankCacheMinutes), cancellationToken);
            return entries;
        }

        public async Task<List<LeagueEntryDto>> GetLeagueEntriesByPuuidAsync(string puuid, string platform, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"league-puuid:{platform}:{puuid}");
            var cached = await _cacheService.GetAsync<List<LeagueEntryDto>>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var url = $"https://{platform}.api.riotgames.com/lol/league/v4/entries/by-puuid/{puuid}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return [];
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var entries = JsonSerializer.Deserialize<List<LeagueEntryDto>>(content, JsonOptions()) ?? [];
            await _cacheService.SetAsync(cacheKey, entries, TimeSpan.FromMinutes(_settings.RankCacheMinutes), cancellationToken);
            return entries;
        }

        public async Task<List<ChampionMasteryDto>> GetTopMasteriesByPuuidAsync(string puuid, string platform, int count = 10, CancellationToken cancellationToken = default)
        {
            var cacheKey = CacheKey($"mastery:{platform}:{puuid}:{count}");
            var cached = await _cacheService.GetAsync<List<ChampionMasteryDto>>(cacheKey, cancellationToken);
            if (cached != null) return cached;

            var url = $"https://{platform}.api.riotgames.com/lol/champion-mastery/v4/champion-masteries/by-puuid/{puuid}/top?count={count}";

            var response = await ExecuteRequestAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return [];
            }

            EnsureSuccessOrThrow(response);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var masteries = JsonSerializer.Deserialize<List<ChampionMasteryDto>>(content, JsonOptions()) ?? [];
            await _cacheService.SetAsync(cacheKey, masteries, TimeSpan.FromMinutes(_settings.ProfileCacheMinutes), cancellationToken);
            return masteries;
        }

        private async Task<HttpResponseMessage> ExecuteRequestAsync(string url, CancellationToken cancellationToken)
        {
            return await _requestQueue.EnqueueAsync(async ct =>
            {
                return await _retryPolicy.ExecuteAsync(async token =>
                {
                    using var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("X-Riot-Token", _settings.ApiKey);

                    var response = await _httpClient.SendAsync(request, token);
                    return await HandleRateLimitResponseAsync(response, token);
                }, ct);
            }, cancellationToken);
        }

        private async Task<HttpResponseMessage> HandleRateLimitResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.StatusCode != HttpStatusCode.TooManyRequests)
            {
                return response;
            }

            var retryAfter = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(1);
            var limitType = response.Headers.TryGetValues("X-Rate-Limit-Type", out var values)
                ? values.FirstOrDefault() ?? "unknown"
                : "unknown";

            _logger.LogWarning("Rate limit hit! Type: {Type}, Retry after: {Seconds}s", limitType, retryAfter.TotalSeconds);
            await Task.Delay(retryAfter, cancellationToken);
            throw new RiotApiException("Rate limit exceeded", 429);
        }

        private static void EnsureSuccessOrThrow(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new RiotApiException("Riot API key invalid or expired. Regenerate the key in the Riot Developer Portal.", 403);
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new RiotApiException("Invalid Riot API request.", 400);
            }

            throw new RiotApiException(
                $"Riot API request failed with status code {(int)response.StatusCode} ({response.StatusCode}).",
                (int)response.StatusCode);
        }

        private static JsonSerializerOptions JsonOptions() => new()
        {
            PropertyNameCaseInsensitive = true
        };

        private string GetRegionalEndpoint(string platformOrRegion)
        {
            var value = platformOrRegion.ToLowerInvariant();
            return value switch
            {
                "br1" or "la1" or "la2" or "na1" => "americas",
                "euw1" or "eun1" or "tr1" or "ru" => "europe",
                "kr" or "jp1" => "asia",
                "oc1" or "ph2" or "sg2" or "th2" or "tw2" or "vn2" => "sea",
                _ => value
            };
        }

        private static string CacheKey(string key) => $"riot:{key}".ToLowerInvariant();
    }
}

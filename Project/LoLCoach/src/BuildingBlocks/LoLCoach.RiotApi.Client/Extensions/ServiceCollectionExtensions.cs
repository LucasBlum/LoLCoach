using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using StackExchange.Redis;

namespace LoLCoach.RiotApi.Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRiotApiClient(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<RiotApiSettings>(configuration.GetSection("RiotApi"));

            services.AddMemoryCache();
            services.AddSingleton<IRiotApiRequestQueue, RiotApiRequestQueue>();

            var redisConnectionString = configuration.GetConnectionString("Redis");
            var hasDistributedCache = services.Any(sd => sd.ServiceType == typeof(IDistributedCache));

            if (!string.IsNullOrWhiteSpace(redisConnectionString))
            {
                services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));
            }

            if (!hasDistributedCache && !string.IsNullOrWhiteSpace(redisConnectionString))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnectionString;
                    options.InstanceName = "LoLCoach:RiotApi:";
                });
            }

            if (!string.IsNullOrWhiteSpace(redisConnectionString) || hasDistributedCache)
            {
                services.AddSingleton<IRiotApiCacheService, DistributedRiotApiCacheService>();
            }
            else
            {
                services.AddSingleton<IRiotApiCacheService, NullRiotApiCacheService>();
            }

            if (!string.IsNullOrWhiteSpace(redisConnectionString))
            {
                services.AddSingleton<ISummonerDiscoveryQueue, RedisSummonerDiscoveryQueue>();
                services.AddSingleton<IRiotApiMaintenanceService, RedisRiotApiMaintenanceService>();
            }
            else
            {
                services.AddSingleton<ISummonerDiscoveryQueue, NullSummonerDiscoveryQueue>();
                services.AddSingleton<IRiotApiMaintenanceService, NullRiotApiMaintenanceService>();
            }

            services.AddHttpClient<IRiotApiClient, RiotApiClient>()
                .SetHandlerLifetime(TimeSpan.FromMinutes(5))
                .AddPolicyHandler(GetRetryPolicy());

            services.AddHttpClient<IDDragonClient, DDragonClient>()
                .SetHandlerLifetime(TimeSpan.FromMinutes(30));

            return services;
        }

        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<Exceptions.RiotApiException>(ex => ex.StatusCode == 429)
                .WaitAndRetryAsync(
                    3,
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }
    }
}

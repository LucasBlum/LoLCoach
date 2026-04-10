using LoLCoach.Summoner.Application.Interfaces;
using LoLCoach.Summoner.Domain.Repositories;
using LoLCoach.Summoner.Infrastructure.Caching;
using LoLCoach.Summoner.Infrastructure.Persistence;
using LoLCoach.Summoner.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LoLCoach.Summoner.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<SummonerDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("SummonerDb"),
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null);
                }));

        // Repositories
        services.AddScoped<ISummonerRepository, SummonerRepository>();
        services.AddScoped<IMatchRepository, MatchRepository>();
        services.AddScoped<ISummonerRankSnapshotRepository, SummonerRankSnapshotRepository>();

        // Redis Cache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "LoLCoach:Summoner:";
        });

        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}
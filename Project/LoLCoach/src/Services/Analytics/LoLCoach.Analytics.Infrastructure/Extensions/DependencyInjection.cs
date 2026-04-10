using LoLCoach.Analytics.Application.Consumers;
using LoLCoach.Analytics.Domain.Repositories;
using LoLCoach.Analytics.Infrastructure.Persistence;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace LoLCoach.Analytics.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // MongoDB
        services.AddSingleton<IMongoClient>(sp =>
        {
            var connectionString = configuration.GetConnectionString("MongoDB");
            return new MongoClient(connectionString);
        });

        services.AddScoped(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase("lolcoach_analytics");
        });

        services.AddScoped<IChampionAnalyticsRepository, ChampionAnalyticsRepository>();
        services.AddScoped<IMatchParticipantStatsRepository, MatchParticipantStatsRepository>();

        // MassTransit com Consumer
        services.AddMassTransit(x =>
        {
            x.AddConsumer<MatchDataCollectedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "lolcoach");
                    h.Password(configuration["RabbitMQ:Password"] ?? "lolcoach123");
                });

                cfg.ReceiveEndpoint("analytics-match-data", e =>
                {
                    e.ConfigureConsumer<MatchDataCollectedConsumer>(context);
                });
            });
        });

        return services;
    }
}
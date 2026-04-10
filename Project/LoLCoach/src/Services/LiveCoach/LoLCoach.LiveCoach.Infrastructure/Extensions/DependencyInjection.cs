using LoLCoach.LiveCoach.Application.Services;
using LoLCoach.LiveCoach.Infrastructure.Configuration;
using LoLCoach.LiveCoach.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace LoLCoach.LiveCoach.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddLiveCoachInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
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

        services.AddScoped<IMatchupRecommendationService, MatchupRecommendationService>();

        var aiSettings = new AiCoachSettings
        {
            Enabled = bool.TryParse(configuration["AiCoach:Enabled"], out var enabled) && enabled,
            Provider = configuration["AiCoach:Provider"] ?? "RuleBased",
            OllamaBaseUrl = configuration["AiCoach:OllamaBaseUrl"] ?? "http://localhost:11434",
            Model = configuration["AiCoach:Model"] ?? "llama3.1:8b",
            MaxTips = int.TryParse(configuration["AiCoach:MaxTips"], out var maxTips) ? maxTips : 3,
            Language = configuration["AiCoach:Language"] ?? "pt-BR"
        };

        services.AddSingleton(aiSettings);
        services.AddHttpClient<IContextualCoachingService, ContextualCoachingService>(client =>
        {
            client.BaseAddress = new Uri(aiSettings.OllamaBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(15);
        });

        return services;
    }
}

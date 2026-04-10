using LoLCoach.Analytics.Domain.Entities;

namespace LoLCoach.Analytics.Domain.Repositories;

public interface IChampionAnalyticsRepository
{
    Task<ChampionAnalytics?> GetByChampionAsync(int championId, string region, string patch, string role, CancellationToken cancellationToken = default);
    Task<List<ChampionAnalytics>> GetTopChampionsByRegionAsync(string region, string? role = null, int minGames = 20, int limit = 10, CancellationToken cancellationToken = default);
    Task AddAsync(ChampionAnalytics analytics, CancellationToken cancellationToken = default);
    Task UpdateAsync(ChampionAnalytics analytics, CancellationToken cancellationToken = default);
}
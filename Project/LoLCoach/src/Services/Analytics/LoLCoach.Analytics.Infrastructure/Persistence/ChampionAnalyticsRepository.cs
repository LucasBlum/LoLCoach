using LoLCoach.Analytics.Domain.Entities;
using LoLCoach.Analytics.Domain.Repositories;
using MongoDB.Driver;

namespace LoLCoach.Analytics.Infrastructure.Persistence
{
    public class ChampionAnalyticsRepository : IChampionAnalyticsRepository
    {
        private readonly IMongoCollection<ChampionAnalytics> _collection;
        private const string SummaryPatch = "ALL";

        public ChampionAnalyticsRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<ChampionAnalytics>("champion_analytics");
        }

        public async Task<ChampionAnalytics?> GetByChampionAsync(int championId, string region, string patch, string role, CancellationToken cancellationToken = default)
        {
            return await _collection.Find(x => x.ChampionId == championId && x.Region == region && x.Patch == patch && x.Role == role)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<ChampionAnalytics>> GetTopChampionsByRegionAsync(string region, string? role = null, int minGames = 20, int limit = 10, CancellationToken cancellationToken = default)
        {
            var query = _collection.Find(x => x.Region == region && x.Patch == SummaryPatch && x.TotalGames >= minGames);

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = _collection.Find(x => x.Region == region && x.Patch == SummaryPatch && x.Role == role && x.TotalGames >= minGames);
            }

            return await query
                .SortByDescending(x => x.TotalGames)
                .ThenByDescending(x => x.WinRate)
                .Limit(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(ChampionAnalytics analytics, CancellationToken cancellationToken = default)
        {
            await _collection.InsertOneAsync(analytics, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(ChampionAnalytics analytics, CancellationToken cancellationToken = default)
        {
            await _collection.ReplaceOneAsync(x => x.Id == analytics.Id, analytics, cancellationToken: cancellationToken);
        }
    }
}

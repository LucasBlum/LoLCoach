using LoLCoach.Analytics.Domain.Entities;
using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.LiveCoach.Application.Services;
using MongoDB.Driver;

namespace LoLCoach.LiveCoach.Infrastructure.Services;

public class MatchupRecommendationService : IMatchupRecommendationService
{
    private readonly IMongoCollection<MatchParticipantStats> _collection;

    private const double MinSimilarityScore = 0.4;
    private const int MinGames = 10;
    private const int MaxResults = 3;
    private const int MaxItemsPerBuild = 5;
    private const int StatsQueryLimit = 500;

    public MatchupRecommendationService(IMongoDatabase database)
    {
        _collection = database.GetCollection<MatchParticipantStats>("match_participant_stats");
    }

    public async Task<List<BuildRecommendationDto>> GetRecommendationsAsync(
        int championId,
        List<int> enemyChampionIds,
        string region,
        CancellationToken cancellationToken = default)
    {
        var allStats = await _collection
            .Find(x => x.ChampionId == championId && x.Region == region)
            .Limit(StatsQueryLimit)
            .ToListAsync(cancellationToken);

        if (allStats.Count == 0)
            return [];

        var recommendations = allStats
            .Select(stat => new { stat, score = JaccardSimilarity(enemyChampionIds, stat.EnemyChampionIds) })
            .Where(x => x.score >= MinSimilarityScore)
            .GroupBy(x => BuildFingerprint(x.stat.Items))
            .Where(g => g.Count() >= MinGames)
            .Select(g => new BuildRecommendationDto
            {
                Items = g.First().stat.Items.OrderBy(i => i).Take(MaxItemsPerBuild).ToList(),
                WinRate = Math.Round(g.Count(x => x.stat.Win) / (double)g.Count() * 100, 1),
                Games = g.Count()
            })
            .OrderByDescending(b => b.WinRate)
            .Take(MaxResults)
            .ToList();

        return recommendations;
    }

    private static double JaccardSimilarity(List<int> a, List<int> b)
    {
        if (a.Count == 0 && b.Count == 0) return 1.0;
        var setA = new HashSet<int>(a);
        var setB = new HashSet<int>(b);
        var intersection = setA.Intersect(setB).Count();
        var union = setA.Union(setB).Count();
        return union == 0 ? 0 : (double)intersection / union;
    }

    private static string BuildFingerprint(List<int> items)
        => string.Join(",", items.OrderBy(i => i).Take(MaxItemsPerBuild));
}

using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.LiveCoach.Domain.ValueObjects;

public class GameRecommendation : ValueObject
{
    public string RecommendationType { get; init; } = string.Empty;
    public List<string> ItemRecommendations { get; init; } = new();
    public List<string> TargetPriorities { get; init; } = new();
    public string Strategy { get; init; } = string.Empty;
    public DateTime GeneratedAt { get; init; }

    public static GameRecommendation Create(List<int> enemyChampions, int yourChampion)
    {
        var items = new List<string>();
        var targets = new List<string>();
        var strategy = "Focus on farming and scaling";

        // Lógica básica de recomendação (você pode expandir)
        if (enemyChampions.Any(c => c == 157)) // Yasuo
        {
            items.Add("Plated Steelcaps");
            targets.Add("Yasuo - High threat assassin");
        }

        if (enemyChampions.Count(c => c > 0) >= 3) // Time com 3+ AP
        {
            items.Add("Mercury's Treads");
            items.Add("Maw of Malmortius");
        }

        return new GameRecommendation
        {
            RecommendationType = "CounterBuild",
            ItemRecommendations = items.Any() ? items : new List<string> { "Follow standard build" },
            TargetPriorities = targets.Any() ? targets : new List<string> { "Focus enemy carries" },
            Strategy = strategy,
            GeneratedAt = DateTime.UtcNow
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return RecommendationType;
        yield return GeneratedAt;
    }
}

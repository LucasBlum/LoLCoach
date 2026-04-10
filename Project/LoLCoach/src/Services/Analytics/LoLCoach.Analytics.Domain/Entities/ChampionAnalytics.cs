using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.Analytics.Domain.Entities;

public class ChampionAnalytics : BaseEntity
{
    public int ChampionId { get; private set; }
    public string ChampionName { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public string Patch { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;

    public int TotalGames { get; private set; }
    public int Wins { get; private set; }
    public double WinRate { get; private set; }
    public int PickCount { get; private set; }
    public int BanCount { get; private set; }

    public Dictionary<string, int> PopularBuilds { get; private set; } = new();
    public Dictionary<string, int> PopularRunes { get; private set; } = new();

    public DateTime LastUpdated { get; private set; }

    private ChampionAnalytics() { }

    public static ChampionAnalytics Create(int championId, string championName, string region, string patch, string role)
    {
        return new ChampionAnalytics
        {
            Id = Guid.NewGuid(),
            ChampionId = championId,
            ChampionName = championName,
            Region = region,
            Patch = patch,
            Role = role,
            LastUpdated = DateTime.UtcNow
        };
    }

    public void UpdateStats(int wins, int games)
    {
        TotalGames += games;
        Wins += wins;
        WinRate = TotalGames == 0 ? 0 : (Wins / (double)TotalGames) * 100;
        LastUpdated = DateTime.UtcNow;
    }

    public void IncrementPick() => PickCount++;
    public void IncrementBan() => BanCount++;

    public void RegisterBuild(IEnumerable<int> items)
    {
        var buildKey = string.Join('-', items.Where(i => i > 0).Take(5));
        if (string.IsNullOrWhiteSpace(buildKey))
        {
            return;
        }

        PopularBuilds[buildKey] = PopularBuilds.TryGetValue(buildKey, out var count)
            ? count + 1
            : 1;
        LastUpdated = DateTime.UtcNow;
    }
}
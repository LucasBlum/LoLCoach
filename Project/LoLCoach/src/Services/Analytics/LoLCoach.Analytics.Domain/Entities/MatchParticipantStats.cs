using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.Analytics.Domain.Entities;

public class MatchParticipantStats : BaseEntity
{
    public string MatchId { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public string Patch { get; private set; } = string.Empty;
    public double GameDurationMinutes { get; private set; }

    public int ChampionId { get; private set; }
    public string ChampionName { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public bool Win { get; private set; }
    public int TeamId { get; private set; }

    public List<int> AllyChampionIds { get; private set; } = new();
    public List<int> EnemyChampionIds { get; private set; } = new();
    public List<int> Items { get; private set; } = new();

    public int Kills { get; private set; }
    public int Deaths { get; private set; }
    public int Assists { get; private set; }
    public double CsPerMin { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private MatchParticipantStats() { }

    public static MatchParticipantStats Create(
        string matchId,
        string region,
        string patch,
        double gameDurationMinutes,
        int championId,
        string championName,
        string role,
        bool win,
        int teamId,
        List<int> allyChampionIds,
        List<int> enemyChampionIds,
        List<int> items,
        int kills,
        int deaths,
        int assists,
        double csPerMin)
    {
        return new MatchParticipantStats
        {
            Id = Guid.NewGuid(),
            MatchId = matchId,
            Region = region,
            Patch = patch,
            GameDurationMinutes = gameDurationMinutes,
            ChampionId = championId,
            ChampionName = championName,
            Role = role,
            Win = win,
            TeamId = teamId,
            AllyChampionIds = allyChampionIds,
            EnemyChampionIds = enemyChampionIds,
            Items = items,
            Kills = kills,
            Deaths = deaths,
            Assists = assists,
            CsPerMin = csPerMin,
            CreatedAt = DateTime.UtcNow
        };
    }
}

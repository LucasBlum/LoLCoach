using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.LiveCoach.Domain.Entities;

public class LiveGame : BaseEntity
{
    public string GameId { get; private set; } = string.Empty;
    public string Puuid { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public List<ChampionInGame> AllyTeam { get; private set; } = new();
    public List<ChampionInGame> EnemyTeam { get; private set; } = new();
    public DateTime StartedAt { get; private set; }
    public DateTime LastUpdated { get; private set; }

    private LiveGame() { }

    public static LiveGame Create(string gameId, string puuid, string region, List<ChampionInGame> allies, List<ChampionInGame> enemies)
    {
        return new LiveGame
        {
            Id = Guid.NewGuid(),
            GameId = gameId,
            Puuid = puuid,
            Region = region,
            AllyTeam = allies,
            EnemyTeam = enemies,
            StartedAt = DateTime.UtcNow,
            LastUpdated = DateTime.UtcNow
        };
    }

    public void Update()
    {
        LastUpdated = DateTime.UtcNow;
    }

    public class ChampionInGame
    {
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string SummonerName { get; set; } = string.Empty;
        public int TeamId { get; set; }
    }
}
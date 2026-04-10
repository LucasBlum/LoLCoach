using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.Summoner.Domain.Entities;

public class SummonerRankSnapshot : BaseEntity
{
    public Guid SummonerId { get; private set; }
    public Summoner Summoner { get; private set; } = null!;
    public string QueueType { get; private set; } = string.Empty;
    public string Tier { get; private set; } = string.Empty;
    public string Rank { get; private set; } = string.Empty;
    public int LeaguePoints { get; private set; }
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public DateTime RecordedAt { get; private set; }

    private SummonerRankSnapshot() { }

    private SummonerRankSnapshot(
        Guid summonerId,
        string queueType,
        string tier,
        string rank,
        int leaguePoints,
        int wins,
        int losses,
        DateTime recordedAt)
    {
        SummonerId = summonerId;
        QueueType = queueType;
        Tier = tier;
        Rank = rank;
        LeaguePoints = leaguePoints;
        Wins = wins;
        Losses = losses;
        RecordedAt = recordedAt;
    }

    public static SummonerRankSnapshot Create(
        Guid summonerId,
        string queueType,
        string tier,
        string rank,
        int leaguePoints,
        int wins,
        int losses,
        DateTime? recordedAt = null)
    {
        return new SummonerRankSnapshot(
            summonerId,
            queueType,
            tier,
            rank,
            leaguePoints,
            wins,
            losses,
            recordedAt ?? DateTime.UtcNow);
    }
}

namespace LoLCoach.Summoner.Application.DTOs;

public class RankHistoryPointDto
{
    public string QueueType { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public int LeaguePoints { get; set; }
    public DateTime RecordedAt { get; set; }
    public int EloScore { get; set; }
}

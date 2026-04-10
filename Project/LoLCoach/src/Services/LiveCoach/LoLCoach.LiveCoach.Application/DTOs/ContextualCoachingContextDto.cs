namespace LoLCoach.LiveCoach.Application.DTOs;

public class ContextualCoachingContextDto
{
    public string Region { get; set; } = string.Empty;
    public string GameMode { get; set; } = string.Empty;
    public int ElapsedMinutes { get; set; }
    public string YourChampionName { get; set; } = string.Empty;
    public List<ChampionDto> AllyTeam { get; set; } = new();
    public List<ChampionDto> EnemyTeam { get; set; } = new();
    public List<BuildRecommendationDto> BuildRecommendations { get; set; } = new();
    public List<string> TargetPriorities { get; set; } = new();
    public string Strategy { get; set; } = string.Empty;
}

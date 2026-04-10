namespace LoLCoach.Summoner.Application.DTOs;

public class MatchTimelineDto
{
    public string MatchId { get; set; } = string.Empty;
    public string QueueType { get; set; } = string.Empty;
    public List<MatchTimelinePointDto> Points { get; set; } = new();
}

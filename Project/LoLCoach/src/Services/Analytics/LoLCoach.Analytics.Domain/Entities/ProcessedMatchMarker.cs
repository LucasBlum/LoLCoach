namespace LoLCoach.Analytics.Domain.Entities;

public class ProcessedMatchMarker
{
    public string MatchId { get; set; } = string.Empty;

    public DateTime ProcessedAtUtc { get; set; } = DateTime.UtcNow;
}

namespace LoLCoach.LiveCoach.Application.DTOs;

public class BuildRecommendationDto
{
    public List<int> Items { get; set; } = new();
    public double WinRate { get; set; }
    public int Games { get; set; }
}

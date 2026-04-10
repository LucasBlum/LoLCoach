namespace LoLCoach.Summoner.Application.DTOs;

public class TeamOverviewDto
{
    public string Name { get; set; } = string.Empty;
    public int TotalKills { get; set; }
    public int TotalDeaths { get; set; }
    public int TotalAssists { get; set; }
    public List<MatchParticipantSummaryDto> Participants { get; set; } = new();
}

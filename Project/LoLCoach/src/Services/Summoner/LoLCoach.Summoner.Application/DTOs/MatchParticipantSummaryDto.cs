namespace LoLCoach.Summoner.Application.DTOs;

public class MatchParticipantSummaryDto
{
    public string Puuid { get; set; } = string.Empty;
    public string SummonerName { get; set; } = string.Empty;
    public string TagLine { get; set; } = string.Empty;
    public int ChampionId { get; set; }
    public string ChampionName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public double Kda { get; set; }
    public int Cs { get; set; }
    public bool Win { get; set; }
    public List<int> Items { get; set; } = new();
}

namespace LoLCoach.Summoner.Application.DTOs;

public class MatchTimelinePointDto
{
    public int Minute { get; set; }
    public int TotalGoldDiff { get; set; }
    public int TopGoldDiff { get; set; }
    public int JungleGoldDiff { get; set; }
    public int MidGoldDiff { get; set; }
    public int BotGoldDiff { get; set; }
    public int SupportGoldDiff { get; set; }
}

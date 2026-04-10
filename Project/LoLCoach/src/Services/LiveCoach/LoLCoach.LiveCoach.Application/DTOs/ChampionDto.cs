namespace LoLCoach.LiveCoach.Application.DTOs
{
    public class ChampionDto
    {
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string SummonerName { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
    }
}

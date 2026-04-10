using LoLCoach.EventBus;

namespace LoLCoach.Summoner.Domain.Events
{
    public class SummonerProfileAnalyzedEvent : IntegrationEvent
    {
        public Guid SummonerId { get; set; }
        public string Puuid { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int TotalGames { get; set; }
        public double WinRate { get; set; }
        public DateTime AnalyzedAt { get; set; }
    }
}

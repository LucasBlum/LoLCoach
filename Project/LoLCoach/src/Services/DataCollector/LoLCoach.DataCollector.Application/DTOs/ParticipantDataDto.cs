namespace LoLCoach.DataCollector.Application.DTOs
{
    public class ParticipantDataDto
    {
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool Win { get; set; }
        public int TeamId { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public int TotalMinionsKilled { get; set; }
        public int NeutralMinionsKilled { get; set; }
        public List<int> Items { get; set; } = new();
    }
}

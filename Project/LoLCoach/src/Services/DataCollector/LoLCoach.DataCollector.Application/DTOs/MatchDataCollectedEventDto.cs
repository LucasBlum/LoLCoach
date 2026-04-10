namespace LoLCoach.DataCollector.Application.DTOs
{
    public class MatchDataCollectedEventDto : EventBus.IntegrationEvent
    {
        public string MatchId { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string GameVersion { get; set; } = string.Empty;
        public int GameDurationSeconds { get; set; }
        public List<ParticipantDataDto> Participants { get; set; } = new();
    }
}

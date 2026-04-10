using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class MatchTimelineResponseDto
{
    [JsonPropertyName("metadata")]
    public MatchMetadataDto Metadata { get; set; } = new();

    [JsonPropertyName("info")]
    public MatchTimelineInfoDto Info { get; set; } = new();
}

public class MatchTimelineInfoDto
{
    [JsonPropertyName("frames")]
    public List<MatchTimelineFrameDto> Frames { get; set; } = new();
}

public class MatchTimelineFrameDto
{
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    [JsonPropertyName("participantFrames")]
    public Dictionary<string, MatchTimelineParticipantFrameDto> ParticipantFrames { get; set; } = new();
}

public class MatchTimelineParticipantFrameDto
{
    [JsonPropertyName("participantId")]
    public int ParticipantId { get; set; }

    [JsonPropertyName("totalGold")]
    public int TotalGold { get; set; }
}

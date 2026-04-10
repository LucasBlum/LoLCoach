using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class MatchDto
{
    [JsonPropertyName("metadata")]
    public MatchMetadataDto Metadata { get; set; } = new();

    [JsonPropertyName("info")]
    public MatchInfoDto Info { get; set; } = new();
}
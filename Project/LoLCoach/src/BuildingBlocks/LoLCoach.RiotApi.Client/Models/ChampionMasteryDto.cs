using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class ChampionMasteryDto
{
    [JsonPropertyName("championId")]
    public int ChampionId { get; set; }

    [JsonPropertyName("championLevel")]
    public int ChampionLevel { get; set; }

    [JsonPropertyName("championPoints")]
    public long ChampionPoints { get; set; }

    [JsonPropertyName("lastPlayTime")]
    public long LastPlayTime { get; set; }

    [JsonPropertyName("tokensEarned")]
    public int TokensEarned { get; set; }
}

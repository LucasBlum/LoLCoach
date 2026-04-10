using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class LeagueEntryDto
{
    [JsonPropertyName("queueType")]
    public string QueueType { get; set; } = string.Empty;

    [JsonPropertyName("tier")]
    public string Tier { get; set; } = string.Empty;

    [JsonPropertyName("rank")]
    public string Rank { get; set; } = string.Empty;

    [JsonPropertyName("summonerId")]
    public string SummonerId { get; set; } = string.Empty;

    [JsonPropertyName("puuid")]
    public string Puuid { get; set; } = string.Empty;

    [JsonPropertyName("leaguePoints")]
    public int LeaguePoints { get; set; }

    [JsonPropertyName("wins")]
    public int Wins { get; set; }

    [JsonPropertyName("losses")]
    public int Losses { get; set; }

    [JsonPropertyName("hotStreak")]
    public bool HotStreak { get; set; }

    [JsonPropertyName("veteran")]
    public bool Veteran { get; set; }

    [JsonPropertyName("freshBlood")]
    public bool FreshBlood { get; set; }
}

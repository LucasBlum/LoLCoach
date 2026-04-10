using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class SummonerDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("accountId")]
    public string AccountId { get; set; } = string.Empty;

    [JsonPropertyName("puuid")]
    public string Puuid { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("profileIconId")]
    public long ProfileIconId { get; set; }

    [JsonPropertyName("revisionDate")]
    public long RevisionDate { get; set; }

    [JsonPropertyName("summonerLevel")]
    public int SummonerLevel { get; set; }
}
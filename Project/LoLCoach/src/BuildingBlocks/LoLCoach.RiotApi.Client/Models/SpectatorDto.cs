using System.Text.Json.Serialization;

namespace LoLCoach.RiotApi.Client.Models;

public class SpectatorDto
{
    [JsonPropertyName("gameId")]
    public long GameId { get; set; }

    [JsonPropertyName("gameMode")]
    public string GameMode { get; set; } = string.Empty;

    [JsonPropertyName("gameStartTime")]
    public long GameStartTime { get; set; }

    [JsonPropertyName("participants")]
    public List<CurrentGameParticipantDto> Participants { get; set; } = new();
}

public class CurrentGameParticipantDto
{
    [JsonPropertyName("championId")]
    public int ChampionId { get; set; }

    [JsonPropertyName("puuid")]
    public string Puuid { get; set; } = string.Empty;

    [JsonPropertyName("summonerName")]
    public string SummonerName { get; set; } = string.Empty;

    [JsonPropertyName("teamId")]
    public int TeamId { get; set; }
}
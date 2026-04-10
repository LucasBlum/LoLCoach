namespace LoLCoach.RiotApi.Client;

public class SummonerDiscoverySeed
{
    public string Puuid { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime EnqueuedAtUtc { get; set; } = DateTime.UtcNow;
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LoLCoach.DataCollector.Worker.Persistence;

public class TrackedSummonerDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    public string Puuid { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime FirstSeenAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime LastSeenAtUtc { get; set; } = DateTime.UtcNow;
}

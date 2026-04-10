using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LoLCoach.DataCollector.Worker.Persistence;

public class ProcessedMatchDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    public string MatchId { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; } = DateTime.UtcNow;
}

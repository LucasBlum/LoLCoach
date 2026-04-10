using LoLCoach.DataCollector.Application.Interfaces;
using MongoDB.Driver;

namespace LoLCoach.DataCollector.Worker.Persistence;

public class CollectionStateRepository : ICollectionStateRepository
{
    private readonly IMongoCollection<ProcessedMatchDocument> _processedMatches;
    private readonly IMongoCollection<TrackedSummonerDocument> _trackedSummoners;

    public CollectionStateRepository(IMongoDatabase database)
    {
        _processedMatches = database.GetCollection<ProcessedMatchDocument>("processed_matches");
        _trackedSummoners = database.GetCollection<TrackedSummonerDocument>("tracked_summoners");
        EnsureIndexes();
    }

    private void EnsureIndexes()
    {
        _processedMatches.Indexes.CreateOne(new CreateIndexModel<ProcessedMatchDocument>(
            Builders<ProcessedMatchDocument>.IndexKeys.Ascending(x => x.MatchId),
            new CreateIndexOptions { Unique = true }));

        _trackedSummoners.Indexes.CreateOne(new CreateIndexModel<TrackedSummonerDocument>(
            Builders<TrackedSummonerDocument>.IndexKeys.Ascending(x => x.Puuid).Ascending(x => x.Region),
            new CreateIndexOptions { Unique = true }));
    }

    public async Task<bool> TryMarkMatchProcessedAsync(string matchId, string region, CancellationToken cancellationToken = default)
    {
        try
        {
            await _processedMatches.InsertOneAsync(new ProcessedMatchDocument
            {
                MatchId = matchId,
                Region = region,
                ProcessedAtUtc = DateTime.UtcNow
            }, cancellationToken: cancellationToken);
            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task UpsertSummonerAsync(string puuid, string region, string source, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(puuid)) return;

        var filter = Builders<TrackedSummonerDocument>.Filter.Eq(x => x.Puuid, puuid) &
                     Builders<TrackedSummonerDocument>.Filter.Eq(x => x.Region, region);

        var update = Builders<TrackedSummonerDocument>.Update
            .SetOnInsert(x => x.FirstSeenAtUtc, DateTime.UtcNow)
            .Set(x => x.Region, region)
            .Set(x => x.Source, source)
            .Set(x => x.LastSeenAtUtc, DateTime.UtcNow);

        await _trackedSummoners.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true }, cancellationToken);
    }

    public async Task CleanupWeeklyAsync(CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-7);
        await _processedMatches.DeleteManyAsync(x => x.ProcessedAtUtc < cutoff, cancellationToken);
        await _trackedSummoners.DeleteManyAsync(x => x.LastSeenAtUtc < cutoff, cancellationToken);
    }
}

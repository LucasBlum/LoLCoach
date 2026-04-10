using LoLCoach.Analytics.Domain.Entities;
using LoLCoach.Analytics.Domain.Repositories;
using MongoDB.Driver;

namespace LoLCoach.Analytics.Infrastructure.Persistence;

public class MatchParticipantStatsRepository : IMatchParticipantStatsRepository
{
    private readonly IMongoCollection<MatchParticipantStats> _collection;
    private readonly IMongoCollection<ProcessedMatchMarker> _processedMatchesCollection;

    public MatchParticipantStatsRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<MatchParticipantStats>("match_participant_stats");
        _processedMatchesCollection = database.GetCollection<ProcessedMatchMarker>("processed_matches");
        EnsureIndexes();
    }

    private void EnsureIndexes()
    {
        var matchIdIndex = Builders<MatchParticipantStats>.IndexKeys.Ascending(x => x.MatchId);
        var compoundIndex = Builders<MatchParticipantStats>.IndexKeys
            .Ascending(x => x.ChampionId)
            .Ascending(x => x.Region);

        _collection.Indexes.CreateOne(new CreateIndexModel<MatchParticipantStats>(matchIdIndex));
        _collection.Indexes.CreateOne(new CreateIndexModel<MatchParticipantStats>(compoundIndex));
        _processedMatchesCollection.Indexes.CreateOne(new CreateIndexModel<ProcessedMatchMarker>(
            Builders<ProcessedMatchMarker>.IndexKeys.Ascending(x => x.MatchId),
            new CreateIndexOptions { Unique = true }));
    }

    public async Task AddAsync(MatchParticipantStats stats, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(stats, cancellationToken: cancellationToken);
    }

    public async Task<bool> ExistsForMatchAsync(string matchId, CancellationToken cancellationToken = default)
    {
        var count = await _collection.CountDocumentsAsync(
            x => x.MatchId == matchId,
            cancellationToken: cancellationToken);
        return count > 0;
    }

    public async Task<bool> TryMarkMatchProcessedAsync(string matchId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _processedMatchesCollection.InsertOneAsync(
                new ProcessedMatchMarker { MatchId = matchId, ProcessedAtUtc = DateTime.UtcNow },
                cancellationToken: cancellationToken);
            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task<List<MatchParticipantStats>> GetByChampionAndRegionAsync(int championId, string region, int limit = 500, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(x => x.ChampionId == championId && x.Region == region)
            .Limit(limit)
            .ToListAsync(cancellationToken);
    }
}

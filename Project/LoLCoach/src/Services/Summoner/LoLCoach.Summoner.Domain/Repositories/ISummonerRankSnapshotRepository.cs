using LoLCoach.Summoner.Domain.Entities;

namespace LoLCoach.Summoner.Domain.Repositories;

public interface ISummonerRankSnapshotRepository
{
    Task AddAsync(SummonerRankSnapshot snapshot, CancellationToken cancellationToken = default);
    Task<List<SummonerRankSnapshot>> GetRecentBySummonerAsync(Guid summonerId, string? queueType = null, int limit = 20, CancellationToken cancellationToken = default);
    Task<SummonerRankSnapshot?> GetLatestBySummonerAsync(Guid summonerId, string queueType, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

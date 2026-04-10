using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Repositories;

public class SummonerRankSnapshotRepository : ISummonerRankSnapshotRepository
{
    private readonly SummonerDbContext _context;

    public SummonerRankSnapshotRepository(SummonerDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(SummonerRankSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await _context.SummonerRankSnapshots.AddAsync(snapshot, cancellationToken);
    }

    public async Task<List<SummonerRankSnapshot>> GetRecentBySummonerAsync(Guid summonerId, string? queueType = null, int limit = 20, CancellationToken cancellationToken = default)
    {
        var query = _context.SummonerRankSnapshots.Where(x => x.SummonerId == summonerId);
        if (!string.IsNullOrWhiteSpace(queueType))
        {
            query = query.Where(x => x.QueueType == queueType);
        }

        return await query
            .OrderByDescending(x => x.RecordedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<SummonerRankSnapshot?> GetLatestBySummonerAsync(Guid summonerId, string queueType, CancellationToken cancellationToken = default)
    {
        return await _context.SummonerRankSnapshots
            .Where(x => x.SummonerId == summonerId && x.QueueType == queueType)
            .OrderByDescending(x => x.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

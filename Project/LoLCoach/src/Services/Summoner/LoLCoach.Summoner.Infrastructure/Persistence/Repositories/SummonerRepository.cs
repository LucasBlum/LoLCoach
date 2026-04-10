using LoLCoach.Summoner.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Repositories;

public class SummonerRepository : ISummonerRepository
{
    private readonly SummonerDbContext _context;

    public SummonerRepository(SummonerDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.Summoner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Summoners
            .Include(s => s.MatchParticipants)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Domain.Entities.Summoner?> GetByPuuidAsync(string puuid, CancellationToken cancellationToken = default)
    {
        return await _context.Summoners
            .Include(s => s.MatchParticipants)
            .FirstOrDefaultAsync(s => s.Puuid == puuid, cancellationToken);
    }

    public async Task<List<Domain.Entities.Summoner>> GetByPuuidsAsync(IEnumerable<string> puuids, CancellationToken cancellationToken = default)
    {
        var list = puuids.Distinct().ToList();
        return await _context.Summoners
            .Where(s => list.Contains(s.Puuid))
            .ToListAsync(cancellationToken);
    }

    public async Task<Domain.Entities.Summoner?> GetByRiotIdAsync(
        string name,
        string tagLine,
        string region,
        CancellationToken cancellationToken = default)
    {
        return await _context.Summoners
            .Include(s => s.MatchParticipants)
            .FirstOrDefaultAsync(s => s.Name == name && s.TagLine == tagLine && s.Region == region, cancellationToken);
    }

    public async Task<Domain.Entities.Summoner?> GetByNameAndRegionAsync(
        string name,
        string region,
        CancellationToken cancellationToken = default)
    {
        return await _context.Summoners
            .Include(s => s.MatchParticipants)
            .FirstOrDefaultAsync(s => s.Name == name && s.Region == region, cancellationToken);
    }

    public async Task AddAsync(Domain.Entities.Summoner summoner, CancellationToken cancellationToken = default)
    {
        await _context.Summoners.AddAsync(summoner, cancellationToken);
    }

    public Task UpdateAsync(Domain.Entities.Summoner summoner, CancellationToken cancellationToken = default)
    {
        _context.Summoners.Update(summoner);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
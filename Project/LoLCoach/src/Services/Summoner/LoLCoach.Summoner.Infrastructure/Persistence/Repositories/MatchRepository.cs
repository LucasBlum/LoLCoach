using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LoLCoach.Summoner.Infrastructure.Persistence.Repositories;

public class MatchRepository : IMatchRepository
{
    private readonly SummonerDbContext _context;

    public MatchRepository(SummonerDbContext context)
    {
        _context = context;
    }

    public async Task<Match?> GetByMatchIdAsync(string matchId, CancellationToken cancellationToken = default)
    {
        return await _context.Matches
            .Include(m => m.Participants)
            .FirstOrDefaultAsync(m => m.MatchId == matchId, cancellationToken);
    }

    public async Task<List<Match>> GetBySummonerPuuidAsync(
        string puuid,
        int count = 20,
        CancellationToken cancellationToken = default)
    {
        return await _context.Matches
            .Include(m => m.Participants)
            .Where(m => m.Participants.Any(p => p.Puuid == puuid))
            .OrderByDescending(m => m.GameCreation)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Match match, CancellationToken cancellationToken = default)
    {
        await _context.Matches.AddAsync(match, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
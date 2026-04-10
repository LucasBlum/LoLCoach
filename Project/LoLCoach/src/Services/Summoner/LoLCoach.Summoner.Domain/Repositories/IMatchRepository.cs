using LoLCoach.Summoner.Domain.Entities;

namespace LoLCoach.Summoner.Domain.Repositories
{
    public interface IMatchRepository
    {
        Task<Match?> GetByMatchIdAsync(string matchId, CancellationToken cancellationToken = default);
        Task<List<Match>> GetBySummonerPuuidAsync(string puuid, int count = 20, CancellationToken cancellationToken = default);
        Task AddAsync(Match match, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

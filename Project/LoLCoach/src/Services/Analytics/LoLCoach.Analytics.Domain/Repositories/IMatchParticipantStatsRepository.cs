using LoLCoach.Analytics.Domain.Entities;

namespace LoLCoach.Analytics.Domain.Repositories;

public interface IMatchParticipantStatsRepository
{
    Task AddAsync(MatchParticipantStats stats, CancellationToken cancellationToken = default);
    Task<bool> ExistsForMatchAsync(string matchId, CancellationToken cancellationToken = default);
    Task<bool> TryMarkMatchProcessedAsync(string matchId, CancellationToken cancellationToken = default);
    Task<List<MatchParticipantStats>> GetByChampionAndRegionAsync(int championId, string region, int limit = 500, CancellationToken cancellationToken = default);
}

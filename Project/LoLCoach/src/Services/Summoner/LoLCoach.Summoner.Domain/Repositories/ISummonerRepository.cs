namespace LoLCoach.Summoner.Domain.Repositories
{
    public interface ISummonerRepository
    {
        Task<Entities.Summoner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Entities.Summoner?> GetByPuuidAsync(string puuid, CancellationToken cancellationToken = default);
        Task<List<Entities.Summoner>> GetByPuuidsAsync(IEnumerable<string> puuids, CancellationToken cancellationToken = default);
        Task<Entities.Summoner?> GetByRiotIdAsync(string name, string tagLine, string region, CancellationToken cancellationToken = default);
        Task<Entities.Summoner?> GetByNameAndRegionAsync(string name, string region, CancellationToken cancellationToken = default);
        Task AddAsync(Entities.Summoner summoner, CancellationToken cancellationToken = default);
        Task UpdateAsync(Entities.Summoner summoner, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

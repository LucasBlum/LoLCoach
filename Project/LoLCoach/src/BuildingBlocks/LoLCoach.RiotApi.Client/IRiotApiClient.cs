using LoLCoach.RiotApi.Client.Models;

namespace LoLCoach.RiotApi.Client;

public interface IRiotApiClient
{
    Task<AccountDto?> GetAccountByRiotIdAsync(
        string gameName, 
        string tagLine, 
        string region, 
        CancellationToken cancellationToken = default);

    Task<AccountDto?> GetAccountByPuuidAsync(
        string puuid,
        string region,
        CancellationToken cancellationToken = default);

    Task<SummonerDto?> GetSummonerByPuuidAsync(
        string puuid, 
        string platform, 
        CancellationToken cancellationToken = default);

    Task<List<string>> GetMatchIdsByPuuidAsync(
        string puuid,
        string region,
        int count = 20,
        CancellationToken cancellationToken = default);

    Task<MatchDto?> GetMatchByIdAsync(
        string matchId,
        string region,
        CancellationToken cancellationToken = default);

    Task<MatchTimelineResponseDto?> GetMatchTimelineByIdAsync(
        string matchId,
        string region,
        CancellationToken cancellationToken = default);

    Task<SpectatorDto?> GetActiveGameAsync(
        string puuid,
        string region,
        CancellationToken cancellationToken = default);

    Task<List<LeagueEntryDto>> GetLeagueEntriesBySummonerIdAsync(
        string encryptedSummonerId,
        string platform,
        CancellationToken cancellationToken = default);

    Task<List<LeagueEntryDto>> GetLeagueEntriesByPuuidAsync(
        string puuid,
        string platform,
        CancellationToken cancellationToken = default);

    Task<List<ChampionMasteryDto>> GetTopMasteriesByPuuidAsync(
        string puuid,
        string platform,
        int count = 10,
        CancellationToken cancellationToken = default);
}
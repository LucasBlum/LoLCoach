using LoLCoach.RiotApi.Client.Models;

namespace LoLCoach.RiotApi.Client;

public interface IDDragonClient
{
    Task<string> GetCurrentVersionAsync(CancellationToken cancellationToken = default);
    Task<ChampionStaticData?> GetChampionByIdAsync(int championId, CancellationToken cancellationToken = default);
    Task<string> GetChampionNameByIdAsync(int championId, CancellationToken cancellationToken = default);
    Task<ItemStaticData?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, ChampionStaticData>> GetAllChampionsAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<int, ItemStaticData>> GetAllItemsAsync(CancellationToken cancellationToken = default);
    string GetChampionIconUrl(string championKey, string version);
    string GetItemIconUrl(int itemId, string version);
    string GetProfileIconUrl(int iconId, string version);
}

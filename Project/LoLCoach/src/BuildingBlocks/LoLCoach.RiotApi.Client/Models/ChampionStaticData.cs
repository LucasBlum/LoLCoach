namespace LoLCoach.RiotApi.Client.Models;

public class ChampionStaticData
{
    public int Id { get; init; }
    public string Key { get; init; } = string.Empty;  // slug, ex: "Aatrox"
    public string Name { get; init; } = string.Empty; // display name, ex: "A'Sol"
    public string Version { get; init; } = string.Empty;
}

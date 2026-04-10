namespace LoLCoach.DataCollector.Worker.Configuration;

public class DataCollectionSettings
{
    public int RunIntervalMinutes { get; set; } = 60;
    public int DefaultMatchLimit { get; set; } = 10;
    public int DiscoveryBatchSize { get; set; } = 25;
    public DayOfWeek WeeklyCleanupDay { get; set; } = DayOfWeek.Sunday;
    public List<SeedSummonerSettings> SeedSummoners { get; set; } = [];
}

public class SeedSummonerSettings
{
    public string Region { get; set; } = "br1";
    public string GameName { get; set; } = string.Empty;
    public string TagLine { get; set; } = string.Empty;
    public int? MatchLimit { get; set; }
}

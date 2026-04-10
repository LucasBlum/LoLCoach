namespace LoLCoach.Summoner.Application.Helpers;

public static class QueueTypeMapper
{
    public const string RankedSolo = "RANKED_SOLO_5x5";
    public const string RankedFlex = "RANKED_FLEX_SR";

    public static string FromQueueId(int queueId)
    {
        return queueId switch
        {
            420 => RankedSolo,
            440 => RankedFlex,
            400 => "NORMAL_DRAFT",
            430 => "NORMAL_BLIND",
            450 => "ARAM",
            700 => "CLASH",
            1700 => "ARENA",
            _ => "OTHER"
        };
    }

    public static bool IsRankedOrFlex(string queueType)
        => queueType is RankedSolo or RankedFlex;

    public static string DisplayName(string queueType)
    {
        return queueType switch
        {
            RankedSolo => "Ranked Solo/Duo",
            RankedFlex => "Ranked Flex",
            "NORMAL_DRAFT" => "Normal Draft",
            "NORMAL_BLIND" => "Normal Blind",
            "ARAM" => "ARAM",
            "CLASH" => "Clash",
            "ARENA" => "Arena",
            _ => "Other"
        };
    }
}

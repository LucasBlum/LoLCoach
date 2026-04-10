using AutoMapper;
using LoLCoach.Summoner.Application.DTOs;
using LoLCoach.Summoner.Domain.Aggregates;
using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.ValueObjects;
using System.Text.Json;

namespace LoLCoach.Summoner.Application.Helpers;

public static class SummonerProfileDtoBuilder
{
    public static SummonerProfileDto Build(
        SummonerProfile profile,
        IMapper mapper,
        string puuid,
        IReadOnlyDictionary<string, (string Name, string TagLine)> playerLookup,
        LeagueEntrySummaryDto? rankedSoloEntry,
        LeagueEntrySummaryDto? rankedFlexEntry,
        List<RankHistoryPointDto> rankedSoloHistory,
        List<RankHistoryPointDto> rankedFlexHistory)
    {
        var dto = mapper.Map<SummonerProfileDto>(profile);
        dto.Name = profile.Summoner.Name;
        dto.TagLine = profile.Summoner.TagLine;
        dto.LastUpdatedAt = DateTime.UtcNow;
        dto.RankedSoloEntry = rankedSoloEntry;
        dto.RankedFlexEntry = rankedFlexEntry;
        dto.RankedSoloHistory = rankedSoloHistory;
        dto.RankedFlexHistory = rankedFlexHistory;

        var allMatches = profile.RecentMatches.OrderByDescending(m => m.GameCreation).ToList();
        dto.RecentMatches = allMatches
            .Select(match => BuildMatch(match, puuid, playerLookup))
            .Where(x => x != null)
            .Cast<MatchSummaryDto>()
            .ToList();

        dto.Statistics = CalculateStatsDto(mapper, allMatches, puuid, QueueTypeMapper.IsRankedOrFlex);
        dto.RankedSoloStatistics = CalculateStatsDto(mapper, allMatches, puuid, queueType => queueType == QueueTypeMapper.RankedSolo);
        dto.RankedFlexStatistics = CalculateStatsDto(mapper, allMatches, puuid, queueType => queueType == QueueTypeMapper.RankedFlex);
        return dto;
    }

    private static StatisticsDto CalculateStatsDto(
        IMapper mapper,
        List<Match> matches,
        string puuid,
        Func<string, bool> queueFilter)
    {
        var participants = matches
            .Where(m => queueFilter(m.QueueType))
            .SelectMany(m => m.Participants)
            .Where(p => p.Puuid == puuid)
            .ToList();

        return mapper.Map<StatisticsDto>(SummonerStats.Calculate(participants));
    }

    private static MatchSummaryDto? BuildMatch(
        Match match,
        string puuid,
        IReadOnlyDictionary<string, (string Name, string TagLine)> playerLookup)
    {
        var participant = match.Participants.FirstOrDefault(p => p.Puuid == puuid);
        if (participant == null)
        {
            return null;
        }

        var allies = match.Participants.Where(p => p.Win == participant.Win).ToList();
        var enemies = match.Participants.Where(p => p.Win != participant.Win).ToList();

        return new MatchSummaryDto
        {
            MatchId = match.MatchId,
            GameCreation = match.GameCreation,
            GameDuration = match.GameDuration,
            GameMode = match.GameMode,
            QueueId = match.QueueId,
            QueueType = QueueTypeMapper.DisplayName(match.QueueType),
            PatchVersion = match.PatchVersion,
            Season = match.GameCreation.Year.ToString(),
            Win = participant.Win,
            ChampionId = participant.ChampionId,
            ChampionName = participant.ChampionName,
            Role = participant.Role,
            Kills = participant.Kills,
            Deaths = participant.Deaths,
            Assists = participant.Assists,
            Cs = participant.TotalMinionsKilled + participant.NeutralMinionsKilled,
            KDA = participant.CalculateKDA(),
            Items = ParseItems(participant.ItemsJson),
            AllyTeam = BuildTeam("Aliados", allies, playerLookup),
            EnemyTeam = BuildTeam("Inimigos", enemies, playerLookup)
        };
    }

    private static TeamOverviewDto BuildTeam(
        string name,
        List<MatchParticipant> participants,
        IReadOnlyDictionary<string, (string Name, string TagLine)> playerLookup)
    {
        return new TeamOverviewDto
        {
            Name = name,
            TotalKills = participants.Sum(p => p.Kills),
            TotalDeaths = participants.Sum(p => p.Deaths),
            TotalAssists = participants.Sum(p => p.Assists),
            Participants = participants.Select(p =>
            {
                var player = playerLookup.TryGetValue(p.Puuid, out var found)
                    ? found
                    : (Name: $"summoner-{p.Puuid[..Math.Min(8, p.Puuid.Length)]}", TagLine: string.Empty);

                return new MatchParticipantSummaryDto
                {
                    Puuid = p.Puuid,
                    SummonerName = player.Name,
                    TagLine = player.TagLine,
                    ChampionId = p.ChampionId,
                    ChampionName = p.ChampionName,
                    Role = p.Role,
                    Kills = p.Kills,
                    Deaths = p.Deaths,
                    Assists = p.Assists,
                    Kda = p.CalculateKDA(),
                    Cs = p.TotalMinionsKilled + p.NeutralMinionsKilled,
                    Win = p.Win,
                    Items = ParseItems(p.ItemsJson)
                };
            }).ToList()
        };
    }

    private static List<int> ParseItems(string itemsJson)
    {
        if (string.IsNullOrWhiteSpace(itemsJson))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<int>>(itemsJson)?.Where(i => i > 0).ToList() ?? [];
        }
        catch
        {
            return [];
        }
    }
}

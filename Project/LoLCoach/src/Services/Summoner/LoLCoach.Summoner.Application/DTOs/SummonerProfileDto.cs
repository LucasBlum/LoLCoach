using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Application.DTOs
{
    public class SummonerProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public int Level { get; set; }
        public long ProfileIconId { get; set; }
        public string Region { get; set; } = string.Empty;
        public DateTime LastUpdatedAt { get; set; }
        public StatisticsDto Statistics { get; set; } = new();
        public StatisticsDto RankedSoloStatistics { get; set; } = new();
        public StatisticsDto RankedFlexStatistics { get; set; } = new();
        public LeagueEntrySummaryDto? RankedSoloEntry { get; set; }
        public LeagueEntrySummaryDto? RankedFlexEntry { get; set; }
        public List<RankHistoryPointDto> RankedSoloHistory { get; set; } = new();
        public List<RankHistoryPointDto> RankedFlexHistory { get; set; } = new();
        public List<MatchSummaryDto> RecentMatches { get; set; } = new();
    }
}

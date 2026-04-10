using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Application.DTOs
{
    public class MatchSummaryDto
    {
        public string MatchId { get; set; } = string.Empty;
        public DateTime GameCreation { get; set; }
        public int GameDuration { get; set; }
        public string GameMode { get; set; } = string.Empty;
        public int QueueId { get; set; }
        public string QueueType { get; set; } = string.Empty;
        public string PatchVersion { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
        public bool Win { get; set; }
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public int Cs { get; set; }
        public double KDA { get; set; }
        public List<int> Items { get; set; } = new();
        public TeamOverviewDto AllyTeam { get; set; } = new();
        public TeamOverviewDto EnemyTeam { get; set; } = new();
    }
}

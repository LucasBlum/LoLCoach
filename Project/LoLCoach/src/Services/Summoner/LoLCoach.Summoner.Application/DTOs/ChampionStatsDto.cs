using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Application.DTOs
{
    public class ChampionStatsDto
    {
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public int Games { get; set; }
        public int Wins { get; set; }
        public double WinRate { get; set; }
        public double AverageKDA { get; set; }
    }
}

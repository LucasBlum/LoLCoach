using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Application.DTOs
{
    public class StatisticsDto
    {
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate { get; set; }
        public double AverageKDA { get; set; }
        public double AverageCS { get; set; }
        public List<ChampionStatsDto> ChampionStats { get; set; } = new();
    }
}

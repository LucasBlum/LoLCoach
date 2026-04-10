using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Analytics.Application.DTOs
{
    public class ChampionRecommendationDto
    {
        public int ChampionId { get; set; }
        public string ChampionName { get; set; } = string.Empty;
        public double WinRate { get; set; }
        public int TotalGames { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}

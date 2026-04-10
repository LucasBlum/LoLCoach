using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.LiveCoach.Application.DTOs
{
    public class LiveGameRecommendationDto
    {
        public string GameId { get; set; } = string.Empty;
        public bool IsInGame { get; set; }
        public List<string> ItemRecommendations { get; set; } = new();
        public List<string> TargetPriorities { get; set; } = new();
        public List<string> ContextualTips { get; set; } = new();
        public string Strategy { get; set; } = string.Empty;
        public List<ChampionDto> AllyTeam { get; set; } = new();
        public List<ChampionDto> EnemyTeam { get; set; } = new();
        public List<BuildRecommendationDto> BuildRecommendations { get; set; } = new();
    }
}

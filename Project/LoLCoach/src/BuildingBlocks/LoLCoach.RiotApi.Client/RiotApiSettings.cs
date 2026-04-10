using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.RiotApi.Client
{
    public class RiotApiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string DDragonBaseUrl { get; set; } = "https://ddragon.leagueoflegends.com";
        public int MaxRequestsPerSecond { get; set; } = 18;
        public int MaxConcurrentRequests { get; set; } = 4;
        public int QueueCapacity { get; set; } = 500;
        public int ProfileCacheMinutes { get; set; } = 15;
        public int RankCacheMinutes { get; set; } = 10;
        public int SpectatorCacheSeconds { get; set; } = 30;
        public int ImmutableCacheDays { get; set; } = 30;
    }
}

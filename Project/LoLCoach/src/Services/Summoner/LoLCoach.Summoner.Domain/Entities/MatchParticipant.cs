using LoLCoach.SharedKernel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Domain.Entities
{
    public class MatchParticipant : BaseEntity
    {
        public Guid MatchId { get; private set; }
        public Match Match { get; private set; } = null!;

        public Guid? SummonerId { get; private set; }
        public Summoner? Summoner { get; private set; }

        public string Puuid { get; private set; }
        public int ChampionId { get; private set; }
        public string ChampionName { get; private set; }
        public string Role { get; private set; }
        public int Kills { get; private set; }
        public int Deaths { get; private set; }
        public int Assists { get; private set; }
        public bool Win { get; private set; }
        public int TotalMinionsKilled { get; private set; }
        public int NeutralMinionsKilled { get; private set; }
        public string ItemsJson { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // EF Core
        private MatchParticipant()
        {
            Puuid = string.Empty;
            ChampionName = string.Empty;
            Role = string.Empty;
            ItemsJson = string.Empty;
        }

        private MatchParticipant(
            Guid matchId,
            string puuid,
            int championId,
            string championName,
            string role,
            int kills,
            int deaths,
            int assists,
            bool win,
            int totalMinionsKilled,
            int neutralMinionsKilled,
            string itemsJson)
        {
            MatchId = matchId;
            Puuid = puuid ?? throw new ArgumentNullException(nameof(puuid));
            ChampionId = championId;
            ChampionName = championName ?? throw new ArgumentNullException(nameof(championName));
            Role = role ?? string.Empty;
            Kills = kills;
            Deaths = deaths;
            Assists = assists;
            Win = win;
            TotalMinionsKilled = totalMinionsKilled;
            NeutralMinionsKilled = neutralMinionsKilled;
            ItemsJson = itemsJson ?? "[]";
            CreatedAt = DateTime.UtcNow;
        }

        public static MatchParticipant Create(
            Guid matchId,
            string puuid,
            int championId,
            string championName,
            string role,
            int kills,
            int deaths,
            int assists,
            bool win,
            int totalMinionsKilled,
            int neutralMinionsKilled,
            string itemsJson)
        {
            return new MatchParticipant(
                matchId,
                puuid,
                championId,
                championName,
                role,
                kills,
                deaths,
                assists,
                win,
                totalMinionsKilled,
                neutralMinionsKilled,
                itemsJson);
        }

        public double CalculateKDA()
        {
            if (Deaths == 0)
                return Kills + Assists;

            return (Kills + Assists) / (double)Deaths;
        }
    }
}

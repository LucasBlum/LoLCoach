using LoLCoach.SharedKernel.Domain;
using LoLCoach.Summoner.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Domain.ValueObjects
{
    public class ChampionStats : ValueObject
    {
        public int ChampionId { get; init; }
        public string ChampionName { get; init; }
        public int Games { get; init; }
        public int Wins { get; init; }
        public double WinRate { get; init; }
        public double AverageKDA { get; init; }

        private ChampionStats()
        {
            ChampionName = string.Empty;
        }

        public static ChampionStats Calculate(int championId, string championName, IEnumerable<MatchParticipant> participants)
        {
            var participantList = participants.ToList();
            var games = participantList.Count;
            var wins = participantList.Count(p => p.Win);

            return new ChampionStats
            {
                ChampionId = championId,
                ChampionName = championName,
                Games = games,
                Wins = wins,
                WinRate = wins / (double)games * 100,
                AverageKDA = participantList.Average(p => p.CalculateKDA())
            };
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return ChampionId;
            yield return Games;
            yield return Wins;
        }
    }
}

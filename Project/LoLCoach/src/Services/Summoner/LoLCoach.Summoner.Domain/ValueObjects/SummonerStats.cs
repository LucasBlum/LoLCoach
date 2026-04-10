using LoLCoach.SharedKernel.Domain;
using LoLCoach.Summoner.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Domain.ValueObjects
{
    public class SummonerStats : ValueObject
    {
        public int TotalGames { get; init; }
        public int Wins { get; init; }
        public int Losses { get; init; }
        public double WinRate { get; init; }
        public double AverageKDA { get; init; }
        public double AverageCS { get; init; }
        public Dictionary<int, ChampionStats> ChampionStatistics { get; init; }

        private SummonerStats()
        {
            ChampionStatistics = new Dictionary<int, ChampionStats>();
        }

        public static SummonerStats Calculate(IEnumerable<MatchParticipant> participants)
        {
            var participantList = participants.ToList();

            if (!participantList.Any())
            {
                return new SummonerStats
                {
                    TotalGames = 0,
                    Wins = 0,
                    Losses = 0,
                    WinRate = 0,
                    AverageKDA = 0,
                    AverageCS = 0,
                    ChampionStatistics = new Dictionary<int, ChampionStats>()
                };
            }

            var totalGames = participantList.Count;
            var wins = participantList.Count(p => p.Win);
            var losses = totalGames - wins;

            var avgKDA = participantList.Average(p => p.CalculateKDA());
            var avgCS = participantList.Average(p => p.TotalMinionsKilled + p.NeutralMinionsKilled);

            var championStats = participantList
                .GroupBy(p => p.ChampionId)
                .ToDictionary(
                    g => g.Key,
                    g => ChampionStats.Calculate(g.Key, g.First().ChampionName, g)
                );

            return new SummonerStats
            {
                TotalGames = totalGames,
                Wins = wins,
                Losses = losses,
                WinRate = wins / (double)totalGames * 100,
                AverageKDA = avgKDA,
                AverageCS = avgCS,
                ChampionStatistics = championStats
            };
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return TotalGames;
            yield return Wins;
            yield return Losses;
            yield return WinRate;
            yield return AverageKDA;
            yield return AverageCS;
        }
    }

}

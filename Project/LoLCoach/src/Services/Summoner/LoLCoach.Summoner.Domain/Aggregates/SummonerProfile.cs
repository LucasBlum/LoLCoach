using LoLCoach.Summoner.Domain.Entities;
using LoLCoach.Summoner.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Domain.Aggregates
{
    public class SummonerProfile
    {
        public Entities.Summoner Summoner { get; private set; }
        public SummonerStats Statistics { get; private set; }
        public List<Match> RecentMatches { get; private set; }

        private SummonerProfile()
        {
            Summoner = null!;
            Statistics = null!;
            RecentMatches = new List<Match>();
        }

        public static SummonerProfile Create(
            Entities.Summoner summoner,
            IEnumerable<MatchParticipant> participants,
            List<Match> matches)
        {
            return new SummonerProfile
            {
                Summoner = summoner ?? throw new ArgumentNullException(nameof(summoner)),
                Statistics = SummonerStats.Calculate(participants),
                RecentMatches = matches ?? new List<Match>()
            };
        }
    }
}

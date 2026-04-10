using LoLCoach.SharedKernel.Domain;

namespace LoLCoach.Summoner.Domain.Entities
{
    public class Summoner : BaseEntity, IAggregateRoot
    {
        public string Puuid { get; private set; }
        public string Name { get; private set; }
        public string TagLine { get; private set; }
        public string Region { get; private set; }
        public int SummonerLevel { get; private set; }
        public long ProfileIconId { get; private set; }
        public DateTime LastUpdated { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<MatchParticipant> _matchParticipants = new();
        public IReadOnlyCollection<MatchParticipant> MatchParticipants => _matchParticipants.AsReadOnly();

        // EF Core
        private Summoner()
        {
            Puuid = string.Empty;
            Name = string.Empty;
            TagLine = string.Empty;
            Region = string.Empty;
        }

        private Summoner(
            string puuid,
            string name,
            string tagLine,
            string region,
            int summonerLevel,
            long profileIconId)
        {
            Puuid = puuid ?? throw new ArgumentNullException(nameof(puuid));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            TagLine = tagLine ?? string.Empty;
            Region = region ?? throw new ArgumentNullException(nameof(region));
            SummonerLevel = summonerLevel;
            ProfileIconId = profileIconId;
            LastUpdated = DateTime.UtcNow;
            CreatedAt = DateTime.UtcNow;
        }

        public static Summoner Create(
            string puuid,
            string name,
            string tagLine,
            string region,
            int summonerLevel,
            long profileIconId)
        {
            return new Summoner(puuid, name, tagLine, region, summonerLevel, profileIconId);
        }

        public void UpdateProfile(string name, string tagLine, int summonerLevel, long profileIconId)
        {
            Name = name;
            TagLine = tagLine ?? string.Empty;
            SummonerLevel = summonerLevel;
            ProfileIconId = profileIconId;
            LastUpdated = DateTime.UtcNow;
        }

        public void AddMatchParticipant(MatchParticipant participant)
        {
            if (participant.Puuid != Puuid)
                throw new InvalidOperationException("Participant does not belong to this summoner");

            _matchParticipants.Add(participant);
        }
    }
}

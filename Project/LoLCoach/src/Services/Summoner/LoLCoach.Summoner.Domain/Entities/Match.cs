using LoLCoach.SharedKernel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoLCoach.Summoner.Domain.Entities
{
    public class Match : BaseEntity
    {
        public string MatchId { get; private set; }
        public string Region { get; private set; }
        public DateTime GameCreation { get; private set; }
        public int GameDuration { get; private set; }
        public string GameMode { get; private set; }
        public int QueueId { get; private set; }
        public string QueueType { get; private set; }
        public string PatchVersion { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<MatchParticipant> _participants = new();
        public IReadOnlyCollection<MatchParticipant> Participants => _participants.AsReadOnly();

        // EF Core
        private Match()
        {
            MatchId = string.Empty;
            Region = string.Empty;
            GameMode = string.Empty;
            QueueType = string.Empty;
            PatchVersion = string.Empty;
        }

        private Match(
            string matchId,
            string region,
            DateTime gameCreation,
            int gameDuration,
            string gameMode,
            int queueId,
            string queueType,
            string patchVersion)
        {
            MatchId = matchId ?? throw new ArgumentNullException(nameof(matchId));
            Region = region ?? throw new ArgumentNullException(nameof(region));
            GameCreation = gameCreation;
            GameDuration = gameDuration;
            GameMode = gameMode ?? throw new ArgumentNullException(nameof(gameMode));
            QueueId = queueId;
            QueueType = queueType ?? string.Empty;
            PatchVersion = patchVersion ?? string.Empty;
            CreatedAt = DateTime.UtcNow;
        }

        public static Match Create(
            string matchId,
            string region,
            DateTime gameCreation,
            int gameDuration,
            string gameMode,
            int queueId,
            string queueType,
            string patchVersion)
        {
            return new Match(matchId, region, gameCreation, gameDuration, gameMode, queueId, queueType, patchVersion);
        }

        public void AddParticipant(MatchParticipant participant)
        {
            _participants.Add(participant);
        }
    }
}

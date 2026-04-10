using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LoLCoach.RiotApi.Client.Models
{
    public class MatchMetadataDto
    {
        [JsonPropertyName("matchId")]
        public string MatchId { get; set; } = string.Empty;

        [JsonPropertyName("participants")]
        public List<string> Participants { get; set; } = new();
    }
}

using LoLCoach.SharedKernel.Results;
using LoLCoach.Summoner.Application.DTOs;
using MediatR;

namespace LoLCoach.Summoner.Application.Commands
{
    public record AnalyzeSummonerCommand : IRequest<Result<SummonerProfileDto>>
    {
        public string GameName { get; init; } = string.Empty;
        public string TagLine { get; init; } = string.Empty;
        public string Region { get; init; } = string.Empty;
        public int MatchCount { get; init; } = 20;
        public bool ForceRefresh { get; init; }
    }
}

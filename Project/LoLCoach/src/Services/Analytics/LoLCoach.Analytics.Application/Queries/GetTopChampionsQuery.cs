using LoLCoach.Analytics.Application.DTOs;
using LoLCoach.SharedKernel.Results;
using MediatR;

namespace LoLCoach.Analytics.Application.Queries
{
    public record GetTopChampionsQuery : IRequest<Result<List<ChampionRecommendationDto>>>
    {
        public string Region { get; init; } = "br1";
        public string? Role { get; init; }
        public int Limit { get; init; } = 10;
        public int MinGames { get; init; } = 20;
    }
}

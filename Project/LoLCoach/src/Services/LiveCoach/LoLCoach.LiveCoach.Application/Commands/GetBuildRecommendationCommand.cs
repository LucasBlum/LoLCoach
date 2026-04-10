using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.SharedKernel.Results;
using MediatR;

namespace LoLCoach.LiveCoach.Application.Commands;

public record GetBuildRecommendationCommand : IRequest<Result<List<BuildRecommendationDto>>>
{
    public int ChampionId { get; init; }
    public List<int> EnemyChampionIds { get; init; } = new();
    public string Region { get; init; } = string.Empty;
}

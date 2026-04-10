using LoLCoach.LiveCoach.Application.Commands;
using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.LiveCoach.Application.Services;
using LoLCoach.SharedKernel.Results;
using MediatR;

namespace LoLCoach.LiveCoach.Application.Handlers;

public class GetBuildRecommendationQueryHandler : IRequestHandler<GetBuildRecommendationCommand, Result<List<BuildRecommendationDto>>>
{
    private readonly IMatchupRecommendationService _matchupService;

    public GetBuildRecommendationQueryHandler(IMatchupRecommendationService matchupService)
    {
        _matchupService = matchupService;
    }

    public async Task<Result<List<BuildRecommendationDto>>> Handle(GetBuildRecommendationCommand request, CancellationToken cancellationToken)
    {
        var recommendations = await _matchupService.GetRecommendationsAsync(
            request.ChampionId,
            request.EnemyChampionIds,
            request.Region,
            cancellationToken);

        return Result.Success(recommendations);
    }
}

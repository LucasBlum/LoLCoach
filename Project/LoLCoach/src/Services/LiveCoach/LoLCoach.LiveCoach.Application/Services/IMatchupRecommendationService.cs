using LoLCoach.LiveCoach.Application.DTOs;

namespace LoLCoach.LiveCoach.Application.Services;

public interface IMatchupRecommendationService
{
    Task<List<BuildRecommendationDto>> GetRecommendationsAsync(
        int championId,
        List<int> enemyChampionIds,
        string region,
        CancellationToken cancellationToken = default);
}

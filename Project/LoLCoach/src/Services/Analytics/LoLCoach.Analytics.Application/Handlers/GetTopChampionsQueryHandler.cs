using LoLCoach.Analytics.Application.DTOs;
using LoLCoach.Analytics.Application.Queries;
using LoLCoach.Analytics.Domain.Repositories;
using LoLCoach.SharedKernel.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LoLCoach.Analytics.Application.Handlers
{
    public class GetTopChampionsQueryHandler : IRequestHandler<GetTopChampionsQuery, Result<List<ChampionRecommendationDto>>>
    {
        private readonly IChampionAnalyticsRepository _repository;
        private readonly ILogger<GetTopChampionsQueryHandler> _logger;

        public GetTopChampionsQueryHandler(IChampionAnalyticsRepository repository, ILogger<GetTopChampionsQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<List<ChampionRecommendationDto>>> Handle(GetTopChampionsQuery request, CancellationToken cancellationToken)
        {
            var analytics = await _repository.GetTopChampionsByRegionAsync(request.Region, request.Role, request.MinGames, request.Limit, cancellationToken);

            var recommendations = analytics
                .Select(a => new ChampionRecommendationDto
                {
                    ChampionId = a.ChampionId,
                    ChampionName = a.ChampionName,
                    WinRate = a.WinRate,
                    TotalGames = a.TotalGames,
                    Role = a.Role
                })
                .ToList();

            return Result.Success(recommendations);
        }
    }
}

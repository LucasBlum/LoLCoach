using LoLCoach.LiveCoach.Application.DTOs;

namespace LoLCoach.LiveCoach.Application.Services;

public interface IContextualCoachingService
{
    Task<List<string>> GenerateTipsAsync(
        ContextualCoachingContextDto context,
        CancellationToken cancellationToken = default);
}

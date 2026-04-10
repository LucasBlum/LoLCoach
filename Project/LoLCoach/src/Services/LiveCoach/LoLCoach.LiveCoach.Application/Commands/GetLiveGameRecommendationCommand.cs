using LoLCoach.LiveCoach.Application.DTOs;
using LoLCoach.SharedKernel.Results;
using MediatR;

namespace LoLCoach.LiveCoach.Application.Commands;

public record GetLiveGameRecommendationCommand : IRequest<Result<LiveGameRecommendationDto>>
{
    public string GameName { get; init; } = string.Empty;
    public string TagLine { get; init; } = string.Empty;
    public string Region { get; init; } = string.Empty;
}
using MediatR;

namespace LoLCoach.DataCollector.Application.Commands;

public record CollectMatchDataCommand : IRequest<int>
{
    public string Region { get; init; } = "br1";
    public string GameName { get; init; } = "Kami";
    public string TagLine { get; init; } = "BR1";
    public string? Puuid { get; init; }
    public int MatchLimit { get; init; } = 100;
}
using LoLCoach.LiveCoach.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace LoLCoach.LiveCoach.API.Hubs;

public class CoachingHub : Hub
{
    private readonly IMediator _mediator;
    private readonly ILogger<CoachingHub> _logger;

    public CoachingHub(IMediator mediator, ILogger<CoachingHub> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task SubscribeToLiveGame(string gameName, string tagLine, string region)
    {
        _logger.LogInformation("Client {ConnectionId} subscribed to {GameName}#{TagLine}", Context.ConnectionId, gameName, tagLine);

        var groupName = $"{gameName}_{tagLine}_{region}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        // Enviar recomendação inicial
        var command = new GetLiveGameRecommendationCommand { GameName = gameName, TagLine = tagLine, Region = region };
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
        {
            await Clients.Caller.SendAsync("ReceiveRecommendation", result.Value);
        }
        else
        {
            await Clients.Caller.SendAsync("Error", result.Error);
        }
    }

    public async Task UnsubscribeFromLiveGame(string gameName, string tagLine, string region)
    {
        var groupName = $"{gameName}_{tagLine}_{region}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        _logger.LogInformation("Client {ConnectionId} unsubscribed from {GameName}#{TagLine}", Context.ConnectionId, gameName, tagLine);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client {ConnectionId} disconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
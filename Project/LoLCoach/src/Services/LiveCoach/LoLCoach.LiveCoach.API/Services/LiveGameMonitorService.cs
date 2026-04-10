using LoLCoach.LiveCoach.API.Hubs;
using LoLCoach.LiveCoach.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace LoLCoach.LiveCoach.API.Services;

public class LiveGameMonitorService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHubContext<CoachingHub> _hubContext;
    private readonly ILogger<LiveGameMonitorService> _logger;

    public LiveGameMonitorService(
        IServiceProvider serviceProvider,
        IHubContext<CoachingHub> hubContext,
        ILogger<LiveGameMonitorService> logger)
    {
        _serviceProvider = serviceProvider;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("LiveGameMonitorService started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // TODO: Buscar lista de jogos monitorados (pode vir de Redis/DB)
                // Por enquanto, só espera
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LiveGameMonitorService");
            }
        }
    }
}
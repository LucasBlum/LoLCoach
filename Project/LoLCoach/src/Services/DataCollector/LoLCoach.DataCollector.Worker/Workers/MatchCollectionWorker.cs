using LoLCoach.DataCollector.Application.Commands;
using LoLCoach.DataCollector.Application.Interfaces;
using LoLCoach.DataCollector.Worker.Configuration;
using LoLCoach.RiotApi.Client;
using MediatR;
using Microsoft.Extensions.Options;

namespace LoLCoach.DataCollector.Worker.Workers;

public class MatchCollectionWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MatchCollectionWorker> _logger;
    private readonly DataCollectionSettings _settings;
    private readonly ISummonerDiscoveryQueue _discoveryQueue;
    private readonly IRiotApiMaintenanceService _maintenanceService;
    private readonly ICollectionStateRepository _collectionStateRepository;
    private DateOnly? _lastCleanupDate;

    public MatchCollectionWorker(
        IServiceProvider serviceProvider,
        IOptions<DataCollectionSettings> settings,
        ISummonerDiscoveryQueue discoveryQueue,
        IRiotApiMaintenanceService maintenanceService,
        ICollectionStateRepository collectionStateRepository,
        ILogger<MatchCollectionWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _settings = settings.Value;
        _discoveryQueue = discoveryQueue;
        _maintenanceService = maintenanceService;
        _collectionStateRepository = collectionStateRepository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Match Collection Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunWeeklyCleanupIfNeededAsync(stoppingToken);

                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var totalMatchesCollected = 0;
                totalMatchesCollected += await ProcessConfiguredSeedsAsync(mediator, stoppingToken);
                totalMatchesCollected += await ProcessDiscoveryQueueAsync(mediator, stoppingToken);

                _logger.LogInformation("Collection cycle completed. Matches: {Count}", totalMatchesCollected);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Match Collection Worker stopping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in collection worker");
            }

            await Task.Delay(TimeSpan.FromMinutes(Math.Max(1, _settings.RunIntervalMinutes)), stoppingToken);
        }
    }

    private async Task<int> ProcessConfiguredSeedsAsync(IMediator mediator, CancellationToken cancellationToken)
    {
        var seeds = _settings.SeedSummoners.Count > 0
            ? _settings.SeedSummoners
            : new List<SeedSummonerSettings>
            {
                new() { Region = "br1", GameName = "Kami", TagLine = "BR1", MatchLimit = _settings.DefaultMatchLimit }
            };

        var total = 0;
        foreach (var seed in seeds)
        {
            try
            {
                total += await mediator.Send(new CollectMatchDataCommand
                {
                    Region = seed.Region,
                    GameName = seed.GameName,
                    TagLine = seed.TagLine,
                    MatchLimit = seed.MatchLimit ?? _settings.DefaultMatchLimit
                }, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error collecting configured seed {GameName}#{TagLine} in {Region}", seed.GameName, seed.TagLine, seed.Region);
            }
        }

        return total;
    }

    private async Task<int> ProcessDiscoveryQueueAsync(IMediator mediator, CancellationToken cancellationToken)
    {
        var items = await _discoveryQueue.DequeueBatchAsync(_settings.DiscoveryBatchSize, cancellationToken);
        var total = 0;

        foreach (var item in items)
        {
            try
            {
                total += await mediator.Send(new CollectMatchDataCommand
                {
                    Region = item.Region,
                    Puuid = item.Puuid,
                    MatchLimit = _settings.DefaultMatchLimit
                }, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error collecting discovered seed {Puuid} in {Region}", item.Puuid, item.Region);
            }
        }

        return total;
    }

    private async Task RunWeeklyCleanupIfNeededAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (DateTime.UtcNow.DayOfWeek != _settings.WeeklyCleanupDay || _lastCleanupDate == today)
        {
            return;
        }

        _logger.LogInformation("Running weekly cleanup for Riot API cache, discovery queue and worker persistence state");
        await _maintenanceService.CleanupWeeklyDataAsync(cancellationToken);
        await _discoveryQueue.ClearAsync(cancellationToken);
        await _collectionStateRepository.CleanupWeeklyAsync(cancellationToken);
        _lastCleanupDate = today;
    }
}
namespace LoLCoach.RiotApi.Client;

public sealed class NullRiotApiMaintenanceService : IRiotApiMaintenanceService
{
    public Task CleanupWeeklyDataAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

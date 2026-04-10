namespace LoLCoach.RiotApi.Client;

public interface IRiotApiMaintenanceService
{
    Task CleanupWeeklyDataAsync(CancellationToken cancellationToken = default);
}

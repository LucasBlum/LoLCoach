namespace LoLCoach.RiotApi.Client;

public interface IRiotApiRequestQueue
{
    Task<T> EnqueueAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);
}

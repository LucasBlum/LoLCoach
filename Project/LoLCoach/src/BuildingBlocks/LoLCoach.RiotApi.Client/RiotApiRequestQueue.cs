using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LoLCoach.RiotApi.Client;

public sealed class RiotApiRequestQueue : IRiotApiRequestQueue, IAsyncDisposable
{
    private readonly Channel<QueuedRequest> _channel;
    private readonly SemaphoreSlim _concurrencySemaphore;
    private readonly SemaphoreSlim _rateLock = new(1, 1);
    private readonly Queue<DateTimeOffset> _requestTimestamps = new();
    private readonly ILogger<RiotApiRequestQueue> _logger;
    private readonly int _maxRequestsPerSecond;
    private readonly Task _processorTask;
    private volatile bool _disposed;

    public RiotApiRequestQueue(
        IOptions<RiotApiSettings> settings,
        ILogger<RiotApiRequestQueue> logger)
    {
        var options = settings.Value;
        _logger = logger;
        _maxRequestsPerSecond = Math.Max(1, options.MaxRequestsPerSecond);
        var maxConcurrentRequests = Math.Max(1, options.MaxConcurrentRequests);
        var queueCapacity = Math.Max(100, options.QueueCapacity);

        _concurrencySemaphore = new SemaphoreSlim(maxConcurrentRequests, maxConcurrentRequests);
        _channel = Channel.CreateBounded<QueuedRequest>(new BoundedChannelOptions(queueCapacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });

        _processorTask = Task.Run(ProcessQueueAsync);

        _logger.LogInformation(
            "Riot API request queue initialized with {MaxRequestsPerSecond} req/s, {MaxConcurrentRequests} concurrent requests, capacity {QueueCapacity}",
            _maxRequestsPerSecond,
            maxConcurrentRequests,
            queueCapacity);
    }

    public async Task<T> EnqueueAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var completion = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var queuedRequest = new QueuedRequest(
            async ct => await operation(ct),
            completion,
            cancellationToken);

        using var registration = cancellationToken.Register(() => completion.TrySetCanceled(cancellationToken));
        await _channel.Writer.WriteAsync(queuedRequest, cancellationToken);

        var result = await completion.Task.WaitAsync(cancellationToken);
        return (T)result!;
    }

    private async Task ProcessQueueAsync()
    {
        await foreach (var request in _channel.Reader.ReadAllAsync())
        {
            _ = ProcessRequestAsync(request);
        }
    }

    private async Task ProcessRequestAsync(QueuedRequest request)
    {
        try
        {
            await WaitForRateLimitSlotAsync(request.CancellationToken);
            await _concurrencySemaphore.WaitAsync(request.CancellationToken);

            try
            {
                var result = await request.Execute(request.CancellationToken);
                request.Completion.TrySetResult(result);
            }
            finally
            {
                _concurrencySemaphore.Release();
            }
        }
        catch (OperationCanceledException ex)
        {
            request.Completion.TrySetCanceled(ex.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error executing Riot API queued request");
            request.Completion.TrySetException(ex);
        }
    }

    private async Task WaitForRateLimitSlotAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            TimeSpan? delay = null;
            await _rateLock.WaitAsync(cancellationToken);
            try
            {
                var now = DateTimeOffset.UtcNow;
                while (_requestTimestamps.Count > 0 && now - _requestTimestamps.Peek() >= TimeSpan.FromSeconds(1))
                {
                    _requestTimestamps.Dequeue();
                }

                if (_requestTimestamps.Count < _maxRequestsPerSecond)
                {
                    _requestTimestamps.Enqueue(now);
                    return;
                }

                delay = _requestTimestamps.Peek().AddSeconds(1) - now;
            }
            finally
            {
                _rateLock.Release();
            }

            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay.Value, cancellationToken);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _channel.Writer.TryComplete();
        await _processorTask;
        _concurrencySemaphore.Dispose();
        _rateLock.Dispose();
    }

    private sealed record QueuedRequest(
        Func<CancellationToken, Task<object?>> Execute,
        TaskCompletionSource<object?> Completion,
        CancellationToken CancellationToken);
}

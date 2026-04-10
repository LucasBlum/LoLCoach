using LoLCoach.EventBus;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace LoLCoach.EventBus.RabbitMQ;

public class RabbitMQEventBus : IEventBus
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<RabbitMQEventBus> _logger;

    public RabbitMQEventBus(
        IPublishEndpoint publishEndpoint,
        ILogger<RabbitMQEventBus> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : class
    {
        try
        {
            await _publishEndpoint.Publish(@event, cancellationToken);

            _logger.LogInformation(
                "Published event {EventType} with ID {EventId}",
                typeof(TEvent).Name,
                @event is IIntegrationEvent integrationEvent ? integrationEvent.EventId : Guid.Empty);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error publishing event {EventType}",
                typeof(TEvent).Name);
            throw;
        }
    }
}
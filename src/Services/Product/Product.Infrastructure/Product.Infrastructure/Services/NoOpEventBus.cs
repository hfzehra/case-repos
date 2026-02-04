using EventBus.Abstractions;
using EventBus.Events;

namespace Product.Infrastructure.Services;

/// <summary>
/// No-operation Event Bus implementation for development when RabbitMQ is not available.
/// </summary>
public class NoOpEventBus : IEventBus
{
    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        // No-op implementation - does nothing
        return Task.CompletedTask;
    }

    public void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>
    {
        // No-op implementation - does nothing
    }

    public void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>
    {
        // No-op implementation - does nothing
    }

    public void Dispose()
    {
        // No-op implementation - nothing to dispose
    }
}

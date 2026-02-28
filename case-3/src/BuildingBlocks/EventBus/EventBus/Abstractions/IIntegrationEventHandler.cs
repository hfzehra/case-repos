using EventBus.Events;

namespace EventBus.Abstractions;

/// <summary>
/// Interface for handling integration events.
/// Follows Single Responsibility Principle - each handler is responsible for one event type.
/// </summary>
/// <typeparam name="TIntegrationEvent">The integration event type</typeparam>
public interface IIntegrationEventHandler<in TIntegrationEvent> where TIntegrationEvent : IntegrationEvent
{
    Task Handle(TIntegrationEvent @event, CancellationToken cancellationToken = default);
}

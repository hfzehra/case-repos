﻿using EventBus.Events;

namespace EventBus.Abstractions;

/// <summary>
/// Event Bus interface for publishing and subscribing to integration events.
/// Follows Dependency Inversion Principle (DIP) - high-level modules depend on abstractions.
/// </summary>
public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IntegrationEvent;
    void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>;
    void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>;
    void Dispose();
}


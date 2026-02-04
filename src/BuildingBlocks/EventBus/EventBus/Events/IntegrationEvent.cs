namespace EventBus.Events;

/// <summary>
/// Base class for integration events.
/// Used for Event-Driven Architecture communication between microservices.
/// </summary>
public abstract class IntegrationEvent
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime CreationDate { get; private set; } = DateTime.UtcNow;
    public string EventType => GetType().Name;
}

namespace NexDesk.Contracts.Events;

/// <summary>
/// Base class for all integration events published to the message broker.
/// </summary>
public abstract class IntegrationEvent
{
    public Guid Id { get; }
    public DateTime OccurredOn { get; }

    protected IntegrationEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }
}

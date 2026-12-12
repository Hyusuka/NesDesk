namespace NexDesk.Domain.Common;

/// <summary>
/// Marker interface for domain events dispatched via MediatR.
/// </summary>
public interface IDomainEvent : MediatR.INotification
{
    /// <summary>
    /// Gets the unique identifier of this event instance.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// Gets the UTC timestamp when the event occurred.
    /// </summary>
    DateTime OccurredAt { get; }
}

namespace NexDesk.Application.Common.Interfaces;

/// <summary>
/// Abstraction for system date and time, to allow for mocking in tests.
/// </summary>
public interface IDateTime
{
    DateTime UtcNow { get; }
    DateTime Now { get; }
}

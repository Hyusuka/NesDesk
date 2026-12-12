namespace NexDesk.Infrastructure.Services;

using NexDesk.Application.Common.Interfaces;

public class DateTimeService : IDateTime
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime Now => DateTime.Now;
}

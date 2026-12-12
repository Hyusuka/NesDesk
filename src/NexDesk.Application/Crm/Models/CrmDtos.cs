namespace NexDesk.Application.Crm.Models;

using NexDesk.Domain.Crm.Enums;

public record CustomerDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? RegistrationNumber { get; init; }
    public string? TaxNumber { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Website { get; init; }
    public CustomerCategory Category { get; init; }
    public string? Notes { get; init; }
    
    public DateTime CreatedAt { get; init; }
}

public record CustomerContactDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? JobTitle { get; init; }
    public bool IsPrimary { get; init; }
}

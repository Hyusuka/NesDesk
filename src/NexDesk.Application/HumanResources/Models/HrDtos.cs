namespace NexDesk.Application.HumanResources.Models;

using NexDesk.Domain.HumanResources.Enums;

public record EmployeeDto(
    Guid Id,
    string EmployeeNumber,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    DateTime HireDate,
    EmploymentStatus Status,
    Guid? DepartmentId,
    string? DepartmentName,
    Guid? PositionId,
    string? PositionName
);

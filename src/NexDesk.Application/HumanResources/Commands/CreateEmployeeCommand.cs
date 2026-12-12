namespace NexDesk.Application.HumanResources.Commands;

using MediatR;
using NexDesk.Domain.Common;
using NexDesk.Domain.HumanResources.Enums;

public record CreateEmployeeCommand(
    string EmployeeNumber,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    DateTime HireDate,
    EmploymentStatus Status,
    Guid? DepartmentId,
    Guid? PositionId,
    Guid? UserId
) : IRequest<Result<Guid>>;

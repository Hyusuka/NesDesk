namespace NexDesk.Application.Organization.Commands;

using MediatR;
using NexDesk.Domain.Common;

public record CreateDepartmentCommand(
    string Code,
    string Name,
    Guid BranchId,
    Guid? ParentDepartmentId) : IRequest<Result<Guid>>;

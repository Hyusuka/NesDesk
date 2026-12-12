namespace NexDesk.Application.Organization.Queries;

using MediatR;
using NexDesk.Application.Organization.Models;
using NexDesk.Domain.Common;

public record GetDepartmentsQuery(Guid? BranchId = null) : IRequest<Result<List<DepartmentDto>>>;

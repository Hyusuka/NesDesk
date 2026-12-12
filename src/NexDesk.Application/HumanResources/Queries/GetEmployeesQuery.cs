namespace NexDesk.Application.HumanResources.Queries;

using MediatR;
using NexDesk.Application.HumanResources.Models;
using NexDesk.Domain.Common;

public record GetEmployeesQuery : IRequest<Result<List<EmployeeDto>>>;

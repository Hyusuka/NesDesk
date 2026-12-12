namespace NexDesk.Application.HumanResources.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.HumanResources.Models;
using NexDesk.Domain.Common;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, Result<List<EmployeeDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetEmployeesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<EmployeeDto>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Select(e => new EmployeeDto(
                e.Id,
                e.EmployeeNumber,
                e.FirstName,
                e.LastName,
                e.Email,
                e.PhoneNumber,
                e.HireDate,
                e.Status,
                e.DepartmentId,
                e.Department != null ? e.Department.Name : null,
                e.PositionId,
                e.Position != null ? e.Position.Title : null
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(employees);
    }
}

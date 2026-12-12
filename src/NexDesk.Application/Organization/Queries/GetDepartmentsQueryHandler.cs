namespace NexDesk.Application.Organization.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Organization.Models;
using NexDesk.Domain.Common;

public class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, Result<List<DepartmentDto>>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetDepartmentsQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<DepartmentDto>>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Departments
            .Include(d => d.Branch)
            .Include(d => d.ParentDepartment)
            .AsQueryable();

        if (request.BranchId.HasValue)
        {
            query = query.Where(d => d.BranchId == request.BranchId.Value);
        }

        var departments = await query
            .OrderBy(d => d.Branch.Name)
            .ThenBy(d => d.Name)
            .Select(d => new DepartmentDto(
                d.Id,
                d.Code,
                d.Name,
                d.BranchId,
                d.Branch.Name,
                d.ParentDepartmentId,
                d.ParentDepartment != null ? d.ParentDepartment.Name : null,
                d.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(departments);
    }
}

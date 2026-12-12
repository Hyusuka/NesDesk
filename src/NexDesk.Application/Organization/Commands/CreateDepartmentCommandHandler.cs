namespace NexDesk.Application.Organization.Commands;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Organization.Entities;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _dbContext;

    public CreateDepartmentCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<Guid>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        // Validate the branch exists
        var branchExists = await _dbContext.Branches.AnyAsync(b => b.Id == request.BranchId, cancellationToken);
        if (!branchExists)
        {
            return Result.Failure<Guid>(new Error("Department.BranchNotFound", $"Branch with ID '{request.BranchId}' was not found."));
        }

        // Validate parent department exists if provided
        if (request.ParentDepartmentId.HasValue)
        {
            var parentExists = await _dbContext.Departments.AnyAsync(d => d.Id == request.ParentDepartmentId.Value, cancellationToken);
            if (!parentExists)
            {
                return Result.Failure<Guid>(new Error("Department.ParentNotFound", $"Parent department with ID '{request.ParentDepartmentId}' was not found."));
            }
        }

        var department = new Department
        {
            Code = request.Code,
            Name = request.Name,
            BranchId = request.BranchId,
            ParentDepartmentId = request.ParentDepartmentId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Departments.Add(department);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(department.Id);
    }
}

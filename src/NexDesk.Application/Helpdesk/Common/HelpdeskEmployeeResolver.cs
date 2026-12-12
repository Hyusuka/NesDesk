namespace NexDesk.Application.Helpdesk.Common;

using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;

internal static class HelpdeskEmployeeResolver
{
    /// <summary>
    /// Resolves a valid employee ID either from the explicitly provided ID or from the authenticated user's linked employee record.
    /// </summary>
    public static async Task<Result<Guid>> ResolveEmployeeIdAsync(
        IApplicationDbContext context,
        ICurrentUser currentUser,
        Guid? explicitEmployeeId,
        string roleLabel,
        CancellationToken cancellationToken)
    {
        if (explicitEmployeeId.HasValue && explicitEmployeeId.Value != Guid.Empty)
        {
            var exists = await context.Employees.AnyAsync(e => e.Id == explicitEmployeeId.Value, cancellationToken);
            if (!exists)
            {
                return Result.Failure<Guid>(new Error("Helpdesk.EmployeeNotFound", $"The specified {roleLabel} employee does not exist."));
            }

            return Result.Success(explicitEmployeeId.Value);
        }

        if (currentUser.Id.HasValue)
        {
            var linkedEmployeeId = await context.Employees
                .Where(e => e.UserId == currentUser.Id.Value)
                .Select(e => (Guid?)e.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (linkedEmployeeId.HasValue)
            {
                return Result.Success(linkedEmployeeId.Value);
            }
        }

        return Result.Failure<Guid>(new Error("Helpdesk.EmployeeRequired", $"A valid {roleLabel} employee ID is required."));
    }
}

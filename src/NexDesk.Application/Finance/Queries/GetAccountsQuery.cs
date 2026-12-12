namespace NexDesk.Application.Finance.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Finance.Models;
using NexDesk.Domain.Common;

public record GetAccountsQuery : IRequest<Result<List<AccountDto>>>;

public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQuery, Result<List<AccountDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAccountsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AccountDto>>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .AsNoTracking()
            .OrderBy(a => a.AccountCode)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                AccountCode = a.AccountCode,
                Name = a.Name,
                Description = a.Description,
                AccountType = a.AccountType,
                IsActive = a.IsActive
            })
            .ToListAsync(cancellationToken);

        return Result.Success(accounts);
    }
}

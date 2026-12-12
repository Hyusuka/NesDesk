namespace NexDesk.Application.Finance.Commands;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Finance.Entities;
using NexDesk.Domain.Finance.Enums;

public record CreateAccountCommand : IRequest<Result<Guid>>
{
    public string AccountCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public AccountType AccountType { get; set; }
}

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateAccountCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AccountCode) || string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<Guid>(new Error("Account.Validation", "Account Code and Name are required."));
        }

        var exists = await _context.Accounts.AnyAsync(a => a.AccountCode == request.AccountCode, cancellationToken);
        if (exists)
        {
            return Result.Failure<Guid>(new Error("Account.Conflict", "Account Code already exists."));
        }

        var account = new Account
        {
            AccountCode = request.AccountCode,
            Name = request.Name,
            Description = request.Description,
            AccountType = request.AccountType,
            IsActive = true
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(account.Id);
    }
}

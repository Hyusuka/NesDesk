namespace NexDesk.Application.Crm.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Crm.Entities;
using NexDesk.Domain.Crm.Enums;

public record CreateCustomerCommand : IRequest<Result<Guid>>
{
    public string Name { get; init; } = string.Empty;
    public string? RegistrationNumber { get; init; }
    public string? TaxNumber { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Website { get; init; }
    public CustomerCategory Category { get; init; }
    public string? Notes { get; init; }
}

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateCustomerCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<Guid>(new Error("Customer.Validation", "Customer name is required."));
        }

        var customer = new Customer
        {
            Name = request.Name,
            RegistrationNumber = request.RegistrationNumber,
            TaxNumber = request.TaxNumber,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Website = request.Website,
            Category = request.Category,
            Notes = request.Notes
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(customer.Id);
    }
}

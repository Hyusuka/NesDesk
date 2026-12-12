namespace NexDesk.Application.Organization.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;
using NexDesk.Domain.Organization.Entities;

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _dbContext;

    public CreateCompanyCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<Guid>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            Name = request.Name,
            RegistrationNumber = request.RegistrationNumber,
            TaxNumber = request.TaxNumber,
            Address = request.Address,
            DefaultCurrencyId = request.DefaultCurrencyId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Companies.Add(company);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(company.Id);
    }
}

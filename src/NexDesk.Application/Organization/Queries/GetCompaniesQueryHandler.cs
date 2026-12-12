namespace NexDesk.Application.Organization.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Application.Organization.Models;
using NexDesk.Domain.Common;

public class GetCompaniesQueryHandler : IRequestHandler<GetCompaniesQuery, Result<List<CompanyDto>>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetCompaniesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<CompanyDto>>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        var companies = await _dbContext.Companies
            .Include(c => c.DefaultCurrency)
            .OrderBy(c => c.Name)
            .Select(c => new CompanyDto(
                c.Id,
                c.Name,
                c.RegistrationNumber,
                c.TaxNumber,
                c.Address,
                c.DefaultCurrencyId,
                c.DefaultCurrency != null ? c.DefaultCurrency.Code : null,
                c.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result.Success(companies);
    }
}

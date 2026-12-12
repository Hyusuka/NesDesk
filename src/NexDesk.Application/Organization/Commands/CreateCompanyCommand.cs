namespace NexDesk.Application.Organization.Commands;

using MediatR;
using NexDesk.Domain.Common;

public record CreateCompanyCommand(
    string Name,
    string RegistrationNumber,
    string TaxNumber,
    string Address,
    Guid? DefaultCurrencyId) : IRequest<Result<Guid>>;

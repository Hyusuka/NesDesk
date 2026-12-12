namespace NexDesk.Application.Organization.Queries;

using MediatR;
using NexDesk.Application.Organization.Models;
using NexDesk.Domain.Common;

public record GetCompaniesQuery : IRequest<Result<List<CompanyDto>>>;

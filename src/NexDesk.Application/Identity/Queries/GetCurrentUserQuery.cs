namespace NexDesk.Application.Identity.Queries;

using MediatR;
using NexDesk.Domain.Common;

public record GetCurrentUserQuery : IRequest<Result<UserDto>>;

public record UserDto(Guid Id, string Username, string Email, string FirstName, string LastName, List<string> Roles, List<string> Permissions);

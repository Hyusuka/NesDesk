namespace NexDesk.Application.Identity.Queries;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IIdentityService _identityService;

    public GetCurrentUserQueryHandler(ICurrentUser currentUser, IIdentityService identityService)
    {
        _currentUser = currentUser;
        _identityService = identityService;
    }

    public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.Id is null)
        {
            return Result.Failure<UserDto>(new Error("Auth.Unauthenticated", "User is not authenticated."));
        }

        var user = await _identityService.GetUserByIdAsync(_currentUser.Id.Value);
        if (user is null)
        {
            return Result.Failure<UserDto>(new Error("Auth.UserNotFound", "User not found."));
        }

        var roles = await _identityService.GetUserRolesAsync(user);
        var permissions = await _identityService.GetUserPermissionsAsync(user);

        var dto = new UserDto(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            roles.ToList(),
            permissions.ToList());

        return Result.Success(dto);
    }
}

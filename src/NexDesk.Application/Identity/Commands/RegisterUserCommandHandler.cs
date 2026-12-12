namespace NexDesk.Application.Identity.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<Guid>>
{
    private readonly IIdentityService _identityService;

    public RegisterUserCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.CreateUserAsync(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Username,
            request.Password);

        if (result.IsFailure)
        {
            return result;
        }

        // Assign role if specified
        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var roleResult = await _identityService.AddToRoleAsync(result.Value, request.Role);
            if (roleResult.IsFailure)
            {
                return Result.Failure<Guid>(roleResult.Error);
            }
        }

        return result;
    }
}

namespace NexDesk.Application.Identity.Commands;

using MediatR;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<TokenResponse>>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IApplicationDbContext _dbContext;

    public LoginCommandHandler(
        IIdentityService identityService,
        IJwtTokenService jwtTokenService,
        IApplicationDbContext dbContext)
    {
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
        _dbContext = dbContext;
    }

    public async Task<Result<TokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find the user
        var user = await _identityService.GetUserByUsernameAsync(request.Username);
        if (user is null)
        {
            return Result.Failure<TokenResponse>(new Error("Auth.InvalidCredentials", "Invalid username or password."));
        }

        // Check if account is active
        if (!user.IsActive)
        {
            return Result.Failure<TokenResponse>(new Error("Auth.AccountDisabled", "This account has been disabled."));
        }

        // Verify password
        var isPasswordValid = await _identityService.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
        {
            return Result.Failure<TokenResponse>(new Error("Auth.InvalidCredentials", "Invalid username or password."));
        }

        // Get permissions for the token
        var permissions = await _identityService.GetUserPermissionsAsync(user);

        // Generate tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user, permissions);
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        // Persist the refresh token
        var refreshToken = new Domain.Identity.Entities.RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var expiresAt = DateTime.UtcNow.AddMinutes(30);

        return Result.Success(new TokenResponse(accessToken, refreshTokenValue, expiresAt));
    }
}

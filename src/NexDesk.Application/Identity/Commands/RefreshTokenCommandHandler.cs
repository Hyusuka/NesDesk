namespace NexDesk.Application.Identity.Commands;

using MediatR;
using Microsoft.EntityFrameworkCore;
using NexDesk.Application.Common.Interfaces;
using NexDesk.Domain.Common;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<TokenResponse>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(
        IApplicationDbContext dbContext,
        IIdentityService identityService,
        IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<TokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Find the existing refresh token
        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
        {
            return Result.Failure<TokenResponse>(new Error("Auth.InvalidToken", "Invalid or expired refresh token."));
        }

        // Get the user
        var user = await _identityService.GetUserByIdAsync(existingToken.UserId);
        if (user is null || !user.IsActive)
        {
            return Result.Failure<TokenResponse>(new Error("Auth.InvalidToken", "User not found or disabled."));
        }

        // Revoke the old token
        existingToken.RevokedAt = DateTime.UtcNow;
        existingToken.ReasonRevoked = "Replaced by new token";

        // Generate new tokens
        var permissions = await _identityService.GetUserPermissionsAsync(user);
        var newAccessToken = _jwtTokenService.GenerateAccessToken(user, permissions);
        var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        existingToken.ReplacedByToken = newRefreshTokenValue;

        // Persist the new refresh token
        var newRefreshToken = new Domain.Identity.Entities.RefreshToken
        {
            Token = newRefreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };
        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var expiresAt = DateTime.UtcNow.AddMinutes(30);
        return Result.Success(new TokenResponse(newAccessToken, newRefreshTokenValue, expiresAt));
    }
}

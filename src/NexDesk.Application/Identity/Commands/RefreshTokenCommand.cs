namespace NexDesk.Application.Identity.Commands;

using FluentValidation;
using MediatR;
using NexDesk.Domain.Common;

public record RefreshTokenCommand(string RefreshToken) : IRequest<Result<TokenResponse>>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(v => v.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.");
    }
}

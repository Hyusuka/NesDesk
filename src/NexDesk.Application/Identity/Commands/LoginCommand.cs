namespace NexDesk.Application.Identity.Commands;

using FluentValidation;
using MediatR;
using NexDesk.Domain.Common;

public record LoginCommand(string Username, string Password) : IRequest<Result<TokenResponse>>;

public record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(v => v.Username)
            .NotEmpty().WithMessage("Username is required.");

        RuleFor(v => v.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}

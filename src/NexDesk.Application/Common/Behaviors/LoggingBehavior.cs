namespace NexDesk.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using NexDesk.Application.Common.Interfaces;
using System.Diagnostics;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUser _currentUser;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger, ICurrentUser currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _currentUser.Id?.ToString() ?? "Anonymous";

        _logger.LogInformation("NexDesk Request: {Name} {@UserId} {@Request}",
            requestName, userId, request);

        var timer = new Stopwatch();
        timer.Start();

        var response = await next();

        timer.Stop();

        _logger.LogInformation("NexDesk Response: {Name} {@UserId} Handled in {ElapsedMilliseconds} ms",
            requestName, userId, timer.ElapsedMilliseconds);

        return response;
    }
}

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NewYear2027.Api.Services;

namespace NewYear2027.Api.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DuplicateRsvpException)
        {
            return false;
        }

        logger.LogInformation("Rejected a duplicate RSVP submission.");
        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "An RSVP already exists for this email address.",
            Detail = "Use a different email address or contact the event organizer.",
            Instance = httpContext.Request.Path,
        }, options: null, contentType: "application/problem+json", cancellationToken);

        return true;
    }
}
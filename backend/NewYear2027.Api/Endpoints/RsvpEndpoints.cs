using Microsoft.AspNetCore.Http.HttpResults;
using NewYear2027.Api.Contracts;
using NewYear2027.Api.Services;

namespace NewYear2027.Api.Endpoints;

public static class RsvpEndpoints
{
    public static WebApplication MapRsvpEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/rsvps").WithTags("RSVPs");

        group.MapPost("", CreateAsync)
            .RequireRateLimiting("rsvp")
            .WithName("CreateRsvp")
            .WithSummary("Reserve places at the New Year's Eve celebration")
            .WithDescription("Creates one reservation per email address. Guest details are never listed publicly.")
            .Produces<RsvpResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetRsvpById")
            .WithSummary("Get a reservation confirmation")
            .Produces<RsvpResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Results<Created<RsvpResponse>, ValidationProblem>> CreateAsync(
        CreateRsvpRequest request,
        IRsvpService service,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.FullName)] = ["Enter your name."],
            });
        }

        var response = await service.CreateAsync(request, cancellationToken);
        return TypedResults.Created($"/api/rsvps/{response.Id}", response);
    }

    private static async Task<Results<Ok<RsvpResponse>, NotFound>> GetByIdAsync(
        Guid id,
        IRsvpService service,
        CancellationToken cancellationToken)
    {
        var response = await service.GetByIdAsync(id, cancellationToken);
        return response is null ? TypedResults.NotFound() : TypedResults.Ok(response);
    }
}
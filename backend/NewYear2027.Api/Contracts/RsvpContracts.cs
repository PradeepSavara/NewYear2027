using System.ComponentModel.DataAnnotations;

namespace NewYear2027.Api.Contracts;

/// <summary>Details submitted to reserve places at the celebration.</summary>
public sealed record CreateRsvpRequest
{
    /// <summary>The name associated with the reservation.</summary>
    [Required, StringLength(100, MinimumLength = 2)]
    public required string FullName { get; init; }

    /// <summary>The email address used to identify this reservation.</summary>
    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    /// <summary>Total places requested, including the person submitting the RSVP.</summary>
    [Range(1, 8)]
    public int GuestCount { get; init; } = 1;
}

/// <summary>Confirmation details returned for a reservation.</summary>
public sealed record RsvpResponse(Guid Id, int GuestCount, DateTimeOffset CreatedAtUtc);
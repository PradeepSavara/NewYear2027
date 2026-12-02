using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NewYear2027.Api.Contracts;
using NewYear2027.Api.Data;
using NewYear2027.Api.Models;

namespace NewYear2027.Api.Services;

public sealed class RsvpService(
    AppDbContext dbContext,
    IRsvpEmailSender emailSender,
    ILogger<RsvpService> logger) : IRsvpService
{
    public async Task<RsvpResponse> CreateAsync(
        CreateRsvpRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        if (await dbContext.Rsvps.AnyAsync(
                rsvp => rsvp.NormalizedEmail == normalizedEmail,
                cancellationToken))
        {
            throw new DuplicateRsvpException();
        }

        var rsvp = new Rsvp(request.FullName.Trim(), email, normalizedEmail, request.GuestCount);
        dbContext.Rsvps.Add(rsvp);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            throw new DuplicateRsvpException();
        }

        try
        {
            await emailSender.SendConfirmationAsync(
                rsvp.Id,
                rsvp.FullName,
                rsvp.Email,
                rsvp.GuestCount,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception,
                "RSVP {RsvpId} was saved, but its confirmation email could not be sent.",
                rsvp.Id);
        }

        return ToResponse(rsvp);
    }

    public async Task<RsvpResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var rsvp = await dbContext.Rsvps
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return rsvp is null ? null : ToResponse(rsvp);
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };

    private static RsvpResponse ToResponse(Rsvp rsvp) =>
        new(rsvp.Id, rsvp.GuestCount, rsvp.CreatedAtUtc);
}

public sealed class DuplicateRsvpException : Exception;
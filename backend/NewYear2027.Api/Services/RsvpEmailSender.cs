using System.Text.Encodings.Web;
using Azure;
using Azure.Communication.Email;

namespace NewYear2027.Api.Services;

public interface IRsvpEmailSender
{
    Task SendConfirmationAsync(
        Guid reservationId,
        string fullName,
        string recipientAddress,
        int guestCount,
        CancellationToken cancellationToken);
}

public sealed class AzureCommunicationEmailSender(
    EmailClient emailClient,
    IConfiguration configuration,
    ILogger<AzureCommunicationEmailSender> logger) : IRsvpEmailSender
{
    private readonly string senderAddress = configuration["AzureCommunicationServices:SenderAddress"]
        ?? throw new InvalidOperationException(
            "Azure Communication Services email sender address is not configured.");

    public async Task SendConfirmationAsync(
        Guid reservationId,
        string fullName,
        string recipientAddress,
        int guestCount,
        CancellationToken cancellationToken)
    {
        var subject = "Your New Year 2027 seat reservation is confirmed";
        var plainText = $"Hello {fullName},\n\n"
            + $"Your reservation for {guestCount} seat(s) has been confirmed.\n"
            + $"Confirmation reference: {reservationId:N}\n\n"
            + "We look forward to celebrating with you!";
        var safeName = HtmlEncoder.Default.Encode(fullName);
        var html = $"<html><body><p>Hello {safeName},</p>"
            + $"<p>Your reservation for <strong>{guestCount}</strong> seat(s) has been confirmed.</p>"
            + $"<p>Confirmation reference: <strong>{reservationId:N}</strong></p>"
            + "<p>We look forward to celebrating with you!</p></body></html>";

        var operation = await emailClient.SendAsync(
            WaitUntil.Completed,
            senderAddress,
            recipientAddress,
            subject,
            html,
            plainText,
            cancellationToken);

        logger.LogInformation(
            "ACS accepted confirmation email operation {EmailOperationId} for RSVP {RsvpId}.",
            operation.Id,
            reservationId);
    }
}
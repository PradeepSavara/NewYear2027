namespace NewYear2027.Api.Models;

public sealed class Rsvp
{
    private Rsvp()
    {
        FullName = string.Empty;
        Email = string.Empty;
        NormalizedEmail = string.Empty;
    }

    public Rsvp(string fullName, string email, string normalizedEmail, int guestCount)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        NormalizedEmail = normalizedEmail;
        GuestCount = guestCount;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string NormalizedEmail { get; private set; }
    public int GuestCount { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
}
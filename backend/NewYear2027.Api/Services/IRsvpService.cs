using NewYear2027.Api.Contracts;

namespace NewYear2027.Api.Services;

public interface IRsvpService
{
    Task<RsvpResponse> CreateAsync(CreateRsvpRequest request, CancellationToken cancellationToken);
    Task<RsvpResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
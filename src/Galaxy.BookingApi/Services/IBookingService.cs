using Galaxy.BookingApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.BookingApi.Services;

/// <summary>
/// Coordinates booking operations and provides the controller-facing application API for this service.
/// </summary>
public interface IBookingService
{
    /// <summary>Gets a page of bookings.</summary>
    Task<PagedResult<BookingDto>> ListAsync(BookingFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets bookings matching the supplied identifiers.</summary>
    Task<IReadOnlyList<BookingDto>> GetManyAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a booking by identifier.</summary>
    Task<BookingDto?> GetAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a booking.</summary>
    Task<BookingDto> CreateAsync(BookingRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a booking.</summary>
    Task<BookingDto?> UpdateAsync(int id, BookingRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a booking.</summary>
    Task<BookingDto?> PatchAsync(int id, BookingPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a booking.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

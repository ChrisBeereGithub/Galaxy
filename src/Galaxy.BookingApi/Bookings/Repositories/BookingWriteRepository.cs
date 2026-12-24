using Galaxy.BookingApi.Bookings.Contracts;
using Galaxy.BookingApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.BookingApi.Bookings.Repositories;

public sealed class BookingWriteRepository(BookingDbContext db, IReadRepository<int, BookingDto, BookingFilter> reader)
    : WriteRepository<Booking, int, BookingDto, BookingFilter, BookingRequest, BookingRequest, BookingPatch>(db, reader)
{
    protected override Booking ToEntity(BookingRequest request)
    {
        var entity = new Booking();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(Booking entity, BookingRequest request)
    {
        entity.BookingReference = request.BookingReference;
        entity.CustomerId = request.CustomerId;
        entity.ShowtimeId = request.ShowtimeId;
        entity.Status = request.Status;
        entity.TotalAmount = request.TotalAmount;
        entity.ExpiresAt = request.ExpiresAt;
    }

    protected override void ApplyPatch(Booking entity, BookingPatch patch)
    {
        entity.BookingReference = patch.BookingReference ?? entity.BookingReference;
        entity.CustomerId = patch.CustomerId ?? entity.CustomerId;
        entity.ShowtimeId = patch.ShowtimeId ?? entity.ShowtimeId;
        entity.Status = patch.Status ?? entity.Status;
        entity.TotalAmount = patch.TotalAmount ?? entity.TotalAmount;
        entity.ExpiresAt = patch.ExpiresAt ?? entity.ExpiresAt;
    }
}

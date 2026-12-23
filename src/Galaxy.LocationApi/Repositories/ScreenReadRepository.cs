using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class ScreenReadRepository(LocationDbContext db)
    : ReadRepository<Screen, int, ScreenDto, ScreenFilter>(db, nameof(Screen.ScreenId),
        e => new ScreenDto(e.ScreenId, e.CinemaId, e.Name, e.TotalCapacity, e.LayoutVersion, e.SeatMatrixJson, e.UpdatedAt))
{
    protected override IQueryable<Screen> ApplyFilter(IQueryable<Screen> query, ScreenFilter filter)
    {
        if (filter.CinemaIds is { Length: > 0 } ids)
        {
            var cinemaIds = ids.ToList();
            query = query.Where(e => cinemaIds.Contains(e.CinemaId));
        }

        return query;
    }
}

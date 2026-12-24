using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Services;

/// <summary>
/// Coordinates location, cinema, screen, and seat matrix template operations for the Location API.
/// </summary>
public sealed class LocationService(
    IReadRepository<int, LocationDto, LocationFilter> locationReader,
    IWriteRepository<int, LocationDto, LocationRequest, LocationRequest, LocationPatch> locationWriter,
    IReadRepository<int, CinemaDto, CinemaFilter> cinemaReader,
    IWriteRepository<int, CinemaDto, CinemaRequest, CinemaRequest, CinemaPatch> cinemaWriter,
    IReadRepository<int, ScreenDto, ScreenFilter> screenReader,
    IWriteRepository<int, ScreenDto, ScreenRequest, ScreenRequest, ScreenPatch> screenWriter,
    IReadRepository<int, SeatMatrixTemplateDto, NoFilter> templateReader,
    IWriteRepository<int, SeatMatrixTemplateDto, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch> templateWriter) : ILocationService
{
    /// <summary>Gets a page of locations.</summary>
    public Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(locationReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets locations matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        locationReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a location by identifier.</summary>
    public Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken) => GetAsync(locationReader, id, cancellationToken);
    /// <summary>Creates a location.</summary>
    public Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken) => locationWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a location.</summary>
    public Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken) => locationWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a location.</summary>
    public Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken) => locationWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a location.</summary>
    public Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken) => locationWriter.DeleteAsync(id, cancellationToken);

    /// <summary>Gets a page of cinemas.</summary>
    public Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(cinemaReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets cinemas matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => cinemaReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a cinema by identifier.</summary>
    public Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken) => GetAsync(cinemaReader, id, cancellationToken);
    /// <summary>Creates a cinema.</summary>
    public Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken) => cinemaWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a cinema.</summary>
    public Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken) => cinemaWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a cinema.</summary>
    public Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken) => cinemaWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a cinema.</summary>
    public Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken) => cinemaWriter.DeleteAsync(id, cancellationToken);

    /// <summary>Gets a page of screens.</summary>
    public Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(screenReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets screens matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => screenReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a screen by identifier.</summary>
    public Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken) => GetAsync(screenReader, id, cancellationToken);
    /// <summary>Creates a screen.</summary>
    public Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken) => screenWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a screen.</summary>
    public Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken) => screenWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a screen.</summary>
    public Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken) => screenWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a screen.</summary>
    public Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken) => screenWriter.DeleteAsync(id, cancellationToken);

    /// <summary>Gets a page of seat matrix templates.</summary>
    public Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(templateReader, filter, page, pageSize, cancellationToken);
    /// <summary>Gets seat matrix templates matching the supplied identifiers.</summary>
    public Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => templateReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    /// <summary>Gets a seat matrix template by identifier.</summary>
    public Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken) => GetAsync(templateReader, id, cancellationToken);
    /// <summary>Creates a seat matrix template.</summary>
    public Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken) => templateWriter.CreateAsync(request, cancellationToken);
    /// <summary>Replaces a seat matrix template.</summary>
    public Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken) => templateWriter.UpdateAsync(id, request, cancellationToken);
    /// <summary>Patches a seat matrix template.</summary>
    public Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken) => templateWriter.PatchAsync(id, patch, cancellationToken);
    /// <summary>Deletes a seat matrix template.</summary>
    public Task<bool> DeleteTemplateAsync(int id, CancellationToken cancellationToken) => templateWriter.DeleteAsync(id, cancellationToken);

    private static async Task<PagedResult<TDto>> PageAsync<TKey, TDto, TFilter>(IReadRepository<TKey, TDto, TFilter> reader, TFilter filter, int page, int pageSize, CancellationToken cancellationToken)
        where TKey : notnull
    {
        var (items, total) = await reader.GetPageAsync(filter, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<TDto>(items, page, pageSize, total);
    }

    private static async Task<TDto?> GetAsync<TKey, TDto, TFilter>(IReadRepository<TKey, TDto, TFilter> reader, TKey id, CancellationToken cancellationToken)
        where TKey : notnull
    {
        var items = await reader.GetByIdsAsync([id], cancellationToken);
        return items.Count == 0 ? default : items[0];
    }
}

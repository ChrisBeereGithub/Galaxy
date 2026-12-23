using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Services;

/// <inheritdoc />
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
    public Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(locationReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        locationReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken) => GetAsync(locationReader, id, cancellationToken);
    public Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken) => locationWriter.CreateAsync(request, cancellationToken);
    public Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken) => locationWriter.UpdateAsync(id, request, cancellationToken);
    public Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken) => locationWriter.PatchAsync(id, patch, cancellationToken);
    public Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken) => locationWriter.DeleteAsync(id, cancellationToken);

    public Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(cinemaReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => cinemaReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken) => GetAsync(cinemaReader, id, cancellationToken);
    public Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken) => cinemaWriter.CreateAsync(request, cancellationToken);
    public Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken) => cinemaWriter.UpdateAsync(id, request, cancellationToken);
    public Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken) => cinemaWriter.PatchAsync(id, patch, cancellationToken);
    public Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken) => cinemaWriter.DeleteAsync(id, cancellationToken);

    public Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(screenReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => screenReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken) => GetAsync(screenReader, id, cancellationToken);
    public Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken) => screenWriter.CreateAsync(request, cancellationToken);
    public Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken) => screenWriter.UpdateAsync(id, request, cancellationToken);
    public Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken) => screenWriter.PatchAsync(id, patch, cancellationToken);
    public Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken) => screenWriter.DeleteAsync(id, cancellationToken);

    public Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken) =>
        PageAsync(templateReader, filter, page, pageSize, cancellationToken);
    public Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) => templateReader.GetByIdsAsync(ids.Distinct().ToList(), cancellationToken);
    public Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken) => GetAsync(templateReader, id, cancellationToken);
    public Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken) => templateWriter.CreateAsync(request, cancellationToken);
    public Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken) => templateWriter.UpdateAsync(id, request, cancellationToken);
    public Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken) => templateWriter.PatchAsync(id, patch, cancellationToken);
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

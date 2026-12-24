using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ILocationService
{
    Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken);

    Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken);

    Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken);

    Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken);

    Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken);

    Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken);

    Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken);

    Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken);

    Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken);

    Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken);

    Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken);

    Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken);

    Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken);

    Task<bool> DeleteTemplateAsync(int id, CancellationToken cancellationToken);
}

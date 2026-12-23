using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

/// <summary>
/// Coordinates location, cinema, screen, and seat matrix template operations for the Location API.
/// </summary>
public interface ILocationService
{
    /// <summary>Gets a page of locations.</summary>
    Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets locations matching the supplied identifiers.</summary>
    Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a location by identifier.</summary>
    Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a location.</summary>
    Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a location.</summary>
    Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a location.</summary>
    Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a location.</summary>
    Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a page of cinemas.</summary>
    Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets cinemas matching the supplied identifiers.</summary>
    Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a cinema by identifier.</summary>
    Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a cinema.</summary>
    Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a cinema.</summary>
    Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a cinema.</summary>
    Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a cinema.</summary>
    Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a page of screens.</summary>
    Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets screens matching the supplied identifiers.</summary>
    Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a screen by identifier.</summary>
    Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a screen.</summary>
    Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a screen.</summary>
    Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a screen.</summary>
    Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a screen.</summary>
    Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a page of seat matrix templates.</summary>
    Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets seat matrix templates matching the supplied identifiers.</summary>
    Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    /// <summary>Gets a seat matrix template by identifier.</summary>
    Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken);

    /// <summary>Creates a seat matrix template.</summary>
    Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken);

    /// <summary>Replaces a seat matrix template.</summary>
    Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken);

    /// <summary>Patches a seat matrix template.</summary>
    Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken);

    /// <summary>Deletes a seat matrix template.</summary>
    Task<bool> DeleteTemplateAsync(int id, CancellationToken cancellationToken);
}

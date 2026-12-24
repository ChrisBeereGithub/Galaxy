using System.Linq.Expressions;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Services;

/// <summary>Coordinates location, cinema, screen, and seat matrix template operations.</summary>
public sealed class LocationService(LocationDbContext db) : ILocationService
{
    private static readonly Expression<Func<Location, LocationDto>> LocationProjection = e =>
        new LocationDto(e.LocationId, e.Name, e.Region, e.CountryCode, e.TimeZoneId, e.CreatedAt);
    private static readonly Expression<Func<Cinema, CinemaDto>> CinemaProjection = e =>
        new CinemaDto(e.CinemaId, e.LocationId, e.Name, e.AddressLine1, e.Postcode, e.Latitude, e.Longitude, e.ExternalPlaceId, e.CreatedAt);
    private static readonly Expression<Func<Screen, ScreenDto>> ScreenProjection = e =>
        new ScreenDto(e.ScreenId, e.CinemaId, e.Name, e.TotalCapacity, e.LayoutVersion, e.SeatMatrixJson, e.UpdatedAt);
    private static readonly Expression<Func<SeatMatrixTemplate, SeatMatrixTemplateDto>> TemplateProjection = e =>
        new SeatMatrixTemplateDto(e.TemplateId, e.Name, e.TemplateJson, e.UpdatedAt);

    public async Task<PagedResult<LocationDto>> ListLocationsAsync(LocationFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Locations.AsNoTracking();
        if (filter.CountryCode is { } country) query = query.Where(e => e.CountryCode == country);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.LocationId).Skip((page - 1) * pageSize).Take(pageSize).Select(LocationProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }
    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Locations.AsNoTracking().Where(e => keys.Contains(e.LocationId)).OrderBy(e => e.LocationId).Select(LocationProjection).ToListAsync(cancellationToken);
    }
    public Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken) =>
        db.Locations.AsNoTracking().Where(e => e.LocationId == id).Select(LocationProjection).SingleOrDefaultAsync(cancellationToken);
    public async Task<LocationDto> CreateLocationAsync(LocationRequest request, CancellationToken cancellationToken)
    {
        var entity = new Location();
        ApplyLocation(entity, request);
        db.Locations.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(entity.LocationId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    public async Task<LocationDto?> UpdateLocationAsync(int id, LocationRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyLocation(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(id, cancellationToken);
    }
    public async Task<LocationDto?> PatchLocationAsync(int id, LocationPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = patch.Name ?? entity.Name;
        entity.Region = patch.Region ?? entity.Region;
        entity.CountryCode = patch.CountryCode ?? entity.CountryCode;
        entity.TimeZoneId = patch.TimeZoneId ?? entity.TimeZoneId;
        await db.SaveChangesAsync(cancellationToken);
        return await GetLocationAsync(id, cancellationToken);
    }
    public async Task<bool> DeleteLocationAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Locations.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PagedResult<CinemaDto>> ListCinemasAsync(CinemaFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Cinemas.AsNoTracking();
        if (filter.LocationIds is { Length: > 0 } ids) { var keys = ids.ToList(); query = query.Where(e => keys.Contains(e.LocationId)); }
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.CinemaId).Skip((page - 1) * pageSize).Take(pageSize).Select(CinemaProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<CinemaDto>> GetCinemasAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Cinemas.AsNoTracking().Where(e => keys.Contains(e.CinemaId)).OrderBy(e => e.CinemaId).Select(CinemaProjection).ToListAsync(cancellationToken);
    }

    public Task<CinemaDto?> GetCinemaAsync(int id, CancellationToken cancellationToken) =>
        db.Cinemas.AsNoTracking().Where(e => e.CinemaId == id).Select(CinemaProjection).SingleOrDefaultAsync(cancellationToken);
    
    public async Task<CinemaDto> CreateCinemaAsync(CinemaRequest request, CancellationToken cancellationToken)
    {
        var entity = new Cinema();
        ApplyCinema(entity, request);
        db.Cinemas.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCinemaAsync(entity.CinemaId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    
    public async Task<CinemaDto?> UpdateCinemaAsync(int id, CinemaRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyCinema(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetCinemaAsync(id, cancellationToken);
    }
    
    public async Task<CinemaDto?> PatchCinemaAsync(int id, CinemaPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.LocationId = patch.LocationId ?? entity.LocationId;
        entity.Name = patch.Name ?? entity.Name;
        entity.AddressLine1 = patch.AddressLine1 ?? entity.AddressLine1;
        entity.Postcode = patch.Postcode ?? entity.Postcode;
        entity.Latitude = patch.Latitude ?? entity.Latitude;
        entity.Longitude = patch.Longitude ?? entity.Longitude;
        entity.ExternalPlaceId = patch.ExternalPlaceId ?? entity.ExternalPlaceId;
        await db.SaveChangesAsync(cancellationToken);
        return await GetCinemaAsync(id, cancellationToken);
    }
    public async Task<bool> DeleteCinemaAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Cinemas.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PagedResult<ScreenDto>> ListScreensAsync(ScreenFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Screens.AsNoTracking();
        if (filter.CinemaIds is { Length: > 0 } ids) { var keys = ids.ToList(); query = query.Where(e => keys.Contains(e.CinemaId)); }
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.ScreenId).Skip((page - 1) * pageSize).Take(pageSize).Select(ScreenProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<ScreenDto>> GetScreensAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.Screens.AsNoTracking().Where(e => keys.Contains(e.ScreenId)).OrderBy(e => e.ScreenId).Select(ScreenProjection).ToListAsync(cancellationToken);
    }

    public Task<ScreenDto?> GetScreenAsync(int id, CancellationToken cancellationToken) =>
        db.Screens.AsNoTracking().Where(e => e.ScreenId == id).Select(ScreenProjection).SingleOrDefaultAsync(cancellationToken);
    
    public async Task<ScreenDto> CreateScreenAsync(ScreenRequest request, CancellationToken cancellationToken)
    {
        var entity = new Screen();
        ApplyScreen(entity, request);
        db.Screens.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(entity.ScreenId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    
    public async Task<ScreenDto?> UpdateScreenAsync(int id, ScreenRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyScreen(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(id, cancellationToken);
    }
    
    public async Task<ScreenDto?> PatchScreenAsync(int id, ScreenPatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.CinemaId = patch.CinemaId ?? entity.CinemaId;
        entity.Name = patch.Name ?? entity.Name;
        entity.SeatMatrixJson = patch.SeatMatrixJson ?? entity.SeatMatrixJson;
        entity.TotalCapacity = patch.TotalCapacity ?? entity.TotalCapacity;
        entity.LayoutVersion = patch.LayoutVersion ?? entity.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetScreenAsync(id, cancellationToken);
    }
    
    public async Task<bool> DeleteScreenAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.Screens.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Screens.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.SeatMatrixTemplates.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.TemplateId).Skip((page - 1) * pageSize).Take(pageSize).Select(TemplateProjection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }
    
    public async Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.SeatMatrixTemplates.AsNoTracking().Where(e => keys.Contains(e.TemplateId)).OrderBy(e => e.TemplateId).Select(TemplateProjection).ToListAsync(cancellationToken);
    }

    public Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken) =>
        db.SeatMatrixTemplates.AsNoTracking().Where(e => e.TemplateId == id).Select(TemplateProjection).SingleOrDefaultAsync(cancellationToken);
    
    public async Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var entity = new SeatMatrixTemplate();
        ApplyTemplate(entity, request);
        db.SeatMatrixTemplates.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(entity.TemplateId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }
    
    public async Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        ApplyTemplate(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(id, cancellationToken);
    }
    public async Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = patch.Name ?? entity.Name;
        entity.TemplateJson = patch.TemplateJson ?? entity.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(id, cancellationToken);
    }
    public async Task<bool> DeleteTemplateAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.SeatMatrixTemplates.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void ApplyLocation(Location entity, LocationRequest request)
    {
        entity.Name = request.Name;
        entity.Region = request.Region;
        entity.CountryCode = request.CountryCode;
        entity.TimeZoneId = request.TimeZoneId;
    }
   
    private static void ApplyCinema(Cinema entity, CinemaRequest request)
    {
        entity.LocationId = request.LocationId;
        entity.Name = request.Name;
        entity.AddressLine1 = request.AddressLine1;
        entity.Postcode = request.Postcode;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.ExternalPlaceId = request.ExternalPlaceId;
    }
    
    private static void ApplyScreen(Screen entity, ScreenRequest request)
    {
        entity.CinemaId = request.CinemaId;
        entity.Name = request.Name;
        entity.SeatMatrixJson = request.SeatMatrixJson;
        entity.TotalCapacity = request.TotalCapacity;
        entity.LayoutVersion = request.LayoutVersion;
        entity.UpdatedAt = DateTime.UtcNow;
    }
    
    private static void ApplyTemplate(SeatMatrixTemplate entity, SeatMatrixTemplateRequest request)
    {
        entity.Name = request.Name;
        entity.TemplateJson = request.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}

using System.Linq.Expressions;
using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Services;

public sealed class SeatMatrixTemplateEntityService(LocationDbContext db) : ISeatMatrixTemplateEntityService
{
    private static readonly Expression<Func<SeatMatrixTemplate, SeatMatrixTemplateDto>> Projection = e =>
        new SeatMatrixTemplateDto(e.TemplateId, e.Name, e.TemplateJson, e.UpdatedAt);

    public async Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.SeatMatrixTemplates.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(e => e.TemplateId).Skip((page - 1) * pageSize).Take(pageSize).Select(Projection).ToListAsync(cancellationToken);
        return new(items, page, pageSize, total);
    }

    public async Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var keys = ids.Distinct().ToList();
        return await db.SeatMatrixTemplates.AsNoTracking().Where(e => keys.Contains(e.TemplateId)).OrderBy(e => e.TemplateId).Select(Projection).ToListAsync(cancellationToken);
    }

    public Task<SeatMatrixTemplateDto?> GetTemplateAsync(Guid id, CancellationToken cancellationToken) =>
        db.SeatMatrixTemplates.AsNoTracking().Where(e => e.TemplateId == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    public async Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var entity = new SeatMatrixTemplate();
        Apply(entity, request);
        db.SeatMatrixTemplates.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(entity.TemplateId, cancellationToken) ?? throw new InvalidOperationException("The created row could not be read back.");
    }

    public async Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(Guid id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        Apply(entity, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(id, cancellationToken);
    }

    public async Task<SeatMatrixTemplateDto?> PatchTemplateAsync(Guid id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return null;
        entity.Name = patch.Name ?? entity.Name;
        entity.TemplateJson = patch.TemplateJson ?? entity.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return await GetTemplateAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await db.SeatMatrixTemplates.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.SeatMatrixTemplates.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Apply(SeatMatrixTemplate entity, SeatMatrixTemplateRequest request)
    {
        entity.Name = request.Name;
        entity.TemplateJson = request.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}

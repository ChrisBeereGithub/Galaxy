using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;
using Galaxy.ServiceDefaults.Writes.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class SeatMatrixTemplateWriteRepository(LocationDbContext db, IReadRepository<int, SeatMatrixTemplateDto, NoFilter> reader)
    : WriteRepository<SeatMatrixTemplate, int, SeatMatrixTemplateDto, NoFilter, SeatMatrixTemplateRequest, SeatMatrixTemplateRequest, SeatMatrixTemplatePatch>(db, reader)
{
    protected override SeatMatrixTemplate ToEntity(SeatMatrixTemplateRequest request)
    {
        var entity = new SeatMatrixTemplate();
        ApplyUpdate(entity, request);
        return entity;
    }

    protected override void ApplyUpdate(SeatMatrixTemplate entity, SeatMatrixTemplateRequest request)
    {
        entity.Name = request.Name;
        entity.TemplateJson = request.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    protected override void ApplyPatch(SeatMatrixTemplate entity, SeatMatrixTemplatePatch patch)
    {
        entity.Name = patch.Name ?? entity.Name;
        entity.TemplateJson = patch.TemplateJson ?? entity.TemplateJson;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}

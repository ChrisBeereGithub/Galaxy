using Galaxy.LocationApi.Contracts;
using Galaxy.LocationApi.Data;
using Galaxy.ServiceDefaults.Reads;
using Galaxy.ServiceDefaults.Reads.Repository;

namespace Galaxy.LocationApi.Repositories;

public sealed class SeatMatrixTemplateReadRepository(LocationDbContext db)
    : ReadRepository<SeatMatrixTemplate, int, SeatMatrixTemplateDto, NoFilter>(db, nameof(SeatMatrixTemplate.TemplateId),
        e => new SeatMatrixTemplateDto(e.TemplateId, e.Name, e.TemplateJson, e.UpdatedAt));

using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ISeatMatrixTemplateEntityService
{
    Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> GetTemplateAsync(Guid id, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(Guid id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> PatchTemplateAsync(Guid id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteTemplateAsync(Guid id, CancellationToken cancellationToken);
}

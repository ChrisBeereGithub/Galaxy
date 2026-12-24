using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

public interface ISeatMatrixTemplateEntityService
{
    Task<PagedResult<SeatMatrixTemplateDto>> ListTemplatesAsync(NoFilter filter, int page, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<SeatMatrixTemplateDto>> GetTemplatesAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> GetTemplateAsync(int id, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto> CreateTemplateAsync(SeatMatrixTemplateRequest request, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> UpdateTemplateAsync(int id, SeatMatrixTemplateRequest request, CancellationToken cancellationToken);
    Task<SeatMatrixTemplateDto?> PatchTemplateAsync(int id, SeatMatrixTemplatePatch patch, CancellationToken cancellationToken);
    Task<bool> DeleteTemplateAsync(int id, CancellationToken cancellationToken);
}

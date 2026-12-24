using Galaxy.LocationApi.Contracts;
using Galaxy.ServiceDefaults.Reads;

namespace Galaxy.LocationApi.Services;

// Location schema domain operations
public sealed class DomainService(
    ILocationEntityService locations,
    ICinemasEntityService cinemas,
    IScreenEntityService screens,
    ISeatMatrixTemplateEntityService templates) : IDomainService
{
   
}

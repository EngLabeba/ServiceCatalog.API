using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.GetPublishedServiceById;

public sealed class GetPublishedServiceByIdHandler(ICatalogReadStore store)
    : IRequestHandler<GetPublishedServiceByIdQuery, ServiceDetailDto?>
{
    public Task<ServiceDetailDto?> HandleAsync(
        GetPublishedServiceByIdQuery request,
        CancellationToken cancellationToken) =>
        store.GetPublishedServiceAsync(request.ServiceId, cancellationToken);
}

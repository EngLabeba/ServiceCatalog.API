using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.ListPublishedServicesByMainCode;

public sealed class ListPublishedServicesByMainCodeHandler(ICatalogReadStore store)
    : IRequestHandler<ListPublishedServicesByMainCodeQuery, ListServicesPage>
{
    public Task<ListServicesPage> HandleAsync(
        ListPublishedServicesByMainCodeQuery request,
        CancellationToken cancellationToken) =>
        store.ListPublishedServicesAsync(request.MainCode, request.Page, request.PageSize, cancellationToken);
}

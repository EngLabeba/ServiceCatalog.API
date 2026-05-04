using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.ListMainClassifications;

public sealed class ListMainClassificationsHandler(ICatalogReadStore store)
    : IRequestHandler<ListMainClassificationsQuery, IReadOnlyList<MainClassificationResponse>>
{
    public Task<IReadOnlyList<MainClassificationResponse>> HandleAsync(
        ListMainClassificationsQuery request,
        CancellationToken cancellationToken) =>
        store.ListMainClassificationsAsync(cancellationToken);
}

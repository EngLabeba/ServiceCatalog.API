using ServiceCatalog.Application.Catalog.Models;

namespace ServiceCatalog.Application.Catalog;

public interface ICatalogReadStore
{
    Task<IReadOnlyList<MainClassificationResponse>> ListMainClassificationsAsync(CancellationToken cancellationToken);

    Task<ListServicesPage> ListPublishedServicesAsync(
        decimal mainCode,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<ServiceDetailDto?> GetPublishedServiceAsync(decimal serviceId, CancellationToken cancellationToken);
}

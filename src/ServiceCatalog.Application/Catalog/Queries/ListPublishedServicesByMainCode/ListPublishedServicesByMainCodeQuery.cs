using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.ListPublishedServicesByMainCode;

public sealed record ListPublishedServicesByMainCodeQuery(
    decimal MainCode,
    int Page,
    int PageSize) : IRequest<ListServicesPage>;

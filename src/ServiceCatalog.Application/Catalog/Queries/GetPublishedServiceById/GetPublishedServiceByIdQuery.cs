using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.GetPublishedServiceById;

public sealed record GetPublishedServiceByIdQuery(decimal ServiceId) : IRequest<ServiceDetailDto?>;

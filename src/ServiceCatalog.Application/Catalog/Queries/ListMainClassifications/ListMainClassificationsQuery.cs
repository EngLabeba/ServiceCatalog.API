using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Catalog.Queries.ListMainClassifications;

public sealed record ListMainClassificationsQuery : IRequest<IReadOnlyList<MainClassificationResponse>>;

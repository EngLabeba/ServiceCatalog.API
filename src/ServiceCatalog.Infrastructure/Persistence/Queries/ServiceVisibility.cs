using ServiceCatalog.Infrastructure.Persistence.Entities;

namespace ServiceCatalog.Infrastructure.Persistence.Queries;

public static class ServiceVisibility
{
    /// <summary>
    /// Published, not soft-deleted, and active row per research.md / data-model.md.
    /// </summary>
    public static IQueryable<ServiceDetail> PubliclyVisible(this IQueryable<ServiceDetail> query) =>
        query.Where(s => s.IsPublished && !s.IsDeleted && s.IsActive);
}

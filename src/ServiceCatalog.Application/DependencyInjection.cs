using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Application.Catalog;
using ServiceCatalog.Application.Catalog.Queries.GetPublishedServiceById;
using ServiceCatalog.Application.Catalog.Queries.ListMainClassifications;
using ServiceCatalog.Application.Catalog.Queries.ListPublishedServicesByMainCode;
using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Common.Behaviors;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRequestDispatcher>(sp =>
        {
            var inner = new RequestDispatcher(sp);
            return new ValidatingRequestDispatcher(sp, inner);
        });

        services.AddTransient<IRequestHandler<ListMainClassificationsQuery, IReadOnlyList<MainClassificationResponse>>,
            ListMainClassificationsHandler>();
        services.AddTransient<IRequestHandler<ListPublishedServicesByMainCodeQuery, ListServicesPage>,
            ListPublishedServicesByMainCodeHandler>();
        services.AddTransient<IRequestHandler<GetPublishedServiceByIdQuery, ServiceDetailDto?>,
            GetPublishedServiceByIdHandler>();

        services.AddSingleton<IValidator<ListPublishedServicesByMainCodeQuery>, ListPublishedServicesByMainCodeValidator>();

        return services;
    }
}

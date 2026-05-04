using FluentValidation;

namespace ServiceCatalog.Application.Catalog.Queries.ListPublishedServicesByMainCode;

public sealed class ListPublishedServicesByMainCodeValidator
    : AbstractValidator<ListPublishedServicesByMainCodeQuery>
{
    public ListPublishedServicesByMainCodeValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

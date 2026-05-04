using Microsoft.AspNetCore.Mvc;
using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Application.Catalog.Queries.GetPublishedServiceById;
using ServiceCatalog.Application.Catalog.Queries.ListMainClassifications;
using ServiceCatalog.Application.Catalog.Queries.ListPublishedServicesByMainCode;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.API.Controllers;

[ApiController]
[Route("api/v1/catalog")]
public sealed class CatalogController(IRequestDispatcher dispatcher) : ControllerBase
{
    [HttpGet("classifications")]
    [ProducesResponseType(typeof(IReadOnlyList<MainClassificationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MainClassificationResponse>>> ListClassifications(
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new ListMainClassificationsQuery(), cancellationToken)
            .ConfigureAwait(false);
        return Ok(result);
    }

    [HttpGet("classifications/{mainCode:decimal}/services")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListServices(
        decimal mainCode,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
                new ListPublishedServicesByMainCodeQuery(mainCode, page, pageSize),
                cancellationToken)
            .ConfigureAwait(false);

        if (!result.MainClassificationExists)
            return NotFound();

        return Ok(new
        {
            page,
            pageSize,
            totalCount = result.TotalCount,
            items = result.Items
        });
    }

    [HttpGet("services/{serviceId:decimal}")]
    [ProducesResponseType(typeof(ServiceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetService(decimal serviceId, CancellationToken cancellationToken)
    {
        var detail = await dispatcher.SendAsync(new GetPublishedServiceByIdQuery(serviceId), cancellationToken)
            .ConfigureAwait(false);
        if (detail is null)
            return NotFound();

        return Ok(detail);
    }
}

using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Versioning.UrlSegment.Api.Contracts.V1;

namespace Versioning.UrlSegment.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "v1")]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsController : ControllerBase
{
    private static readonly IReadOnlyList<ProductResponse> Products =
    [
        new(1, "Widget",  9.99m),
        new(2, "Gadget", 19.99m),
    ];

    /// <summary>Returns all products (v1).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(Products);

    /// <summary>Creates a product (v1).</summary>
    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        var product = new ProductResponse(Products.Count + 1, request.Name, request.Price);
        return StatusCode(StatusCodes.Status201Created, product);
    }
}

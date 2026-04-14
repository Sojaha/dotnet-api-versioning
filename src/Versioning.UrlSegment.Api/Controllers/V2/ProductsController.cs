using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Versioning.UrlSegment.Api.Contracts.V2;

namespace Versioning.UrlSegment.Api.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[ApiExplorerSettings(GroupName = "v2")]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsController : ControllerBase
{
    private static readonly IReadOnlyList<ProductResponse> Products =
    [
        new(1, "Widget",  9.99m, "A small widget", "Tools"),
        new(2, "Gadget", 19.99m, "A cool gadget",  "Electronics"),
    ];

    /// <summary>Returns all products (v2) including description and category.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(Products);

    /// <summary>Creates a product (v2).</summary>
    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        var product = new ProductResponse(Products.Count + 1, request.Name, request.Price, request.Description, request.Category);
        return StatusCode(StatusCodes.Status201Created, product);
    }
}

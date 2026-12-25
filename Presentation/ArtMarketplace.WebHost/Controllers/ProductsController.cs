using ArtMarketplace.WebHost.Requests.Product;
using ArtMarketplace.WebHost.Responses.Product;
using AutoMapper;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController(
    IProductsApplicationService productsService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ProductShortResponse>))]
    public async Task<IActionResult> GetCatalog(
        [FromQuery] string? search,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? artistId,
        [FromQuery] bool onlyPublished,
        CancellationToken cancellationToken)
    {
        var products = await productsService.SearchAsync(
            search, categoryId, artistId, onlyPublished, cancellationToken);

        return Ok(mapper.Map<IEnumerable<ProductShortResponse>>(products));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProductDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await productsService.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return NotFound($"Product with id:{id} not found");

        return Ok(mapper.Map<ProductDetailedResponse>(product));
    }

    [HttpGet("{productId:guid}/stats")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProductStatsResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetStats(Guid productId, CancellationToken cancellationToken)
    {
        var stats = await productsService.GetStatsAsync(productId, cancellationToken);
        if (stats is null)
            return NotFound($"Product with id:{productId} not found");

        return Ok(mapper.Map<ProductStatsResponse>(stats));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ProductDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<Marketplace.Application.Models.Product.CreateProductModel>(request);
        var created = await productsService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Product cannot be created");

        var response = mapper.Map<ProductDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{productId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Update(
        Guid productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await productsService.GetByIdAsync(productId, cancellationToken);
        if (existing is null)
            return NotFound($"Product with id:{productId} not found");

        var updated = await productsService.UpdateAsync(
            request.ArtistId,
            productId,
            request.Title,
            request.Description,
            request.Price,
            request.FileUrl,
            cancellationToken);

        return updated ? NoContent() : BadRequest("Product cannot be updated");
    }

    [HttpPost("publish")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Publish(PublishProductRequest request, CancellationToken cancellationToken)
    {
        var published = await productsService.PublishAsync(request.ArtistId, request.ProductId, cancellationToken);
        return published ? Ok() : BadRequest("Product cannot be published");
    }

    [HttpDelete("{productId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Delete(
        Guid productId,
        [FromQuery] Guid artistId,
        CancellationToken cancellationToken)
    {
        var deleted = await productsService.DeleteAsync(artistId, productId, cancellationToken);
        return deleted ? NoContent() : NotFound($"Product with id:{productId} not found");
    }
}
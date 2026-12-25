using ArtMarketplace.WebHost.Requests.Category;
using ArtMarketplace.WebHost.Responses.Category;
using AutoMapper;
using Marketplace.Application.Models.Category;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class CategoriesController(
    ICategoriesApplicationService categoriesService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CategoryShortResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categories = await categoriesService.GetAllAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<CategoryShortResponse>>(categories));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CategoryDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await categoriesService.GetByIdAsync(id, cancellationToken);
        if (category is null)
            return NotFound($"Category with id:{id} not found");

        return Ok(mapper.Map<CategoryDetailedResponse>(category));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CategoryDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<CreateCategoryModel>(request);
        var created = await categoriesService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Category cannot be created");

        var response = mapper.Map<CategoryDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Update(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var existing = await categoriesService.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return NotFound($"Category with id:{id} not found");

        var updatedModel = existing with
        {
            Name = request.Name,
            Description = request.Description
        };

        var updated = await categoriesService.UpdateAsync(updatedModel, cancellationToken);
        return updated ? NoContent() : BadRequest("Category cannot be updated");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await categoriesService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound($"Category with id:{id} not found");
    }
}
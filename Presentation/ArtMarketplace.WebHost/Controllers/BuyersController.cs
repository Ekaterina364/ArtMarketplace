using ArtMarketplace.WebHost.Requests.Buyer;
using ArtMarketplace.WebHost.Responses.Buyer;
using AutoMapper;
using Marketplace.Application.Models.Buyer;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class BuyersController(
    IBuyersApplicationService buyersService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BuyerShortResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var buyers = await buyersService.GetAllAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<BuyerShortResponse>>(buyers));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BuyerDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var buyer = await buyersService.GetByIdAsync(id, cancellationToken);
        if (buyer is null)
            return NotFound($"Buyer with id:{id} not found");

        return Ok(mapper.Map<BuyerDetailedResponse>(buyer));
    }

    [HttpGet("by-email")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BuyerDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var buyer = await buyersService.GetByEmailAsync(email, cancellationToken);
        if (buyer is null)
            return NotFound($"Buyer with email:{email} not found");

        return Ok(mapper.Map<BuyerDetailedResponse>(buyer));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BuyerDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateBuyerRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<CreateBuyerModel>(request);
        var created = await buyersService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Buyer cannot be created");

        var response = mapper.Map<BuyerDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Update(Guid id, UpdateBuyerRequest request, CancellationToken cancellationToken)
    {
        var existing = await buyersService.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return NotFound($"Buyer with id:{id} not found");

        var updatedModel = existing with { Username = request.Username };
        var updated = await buyersService.UpdateAsync(updatedModel, cancellationToken);
        return updated ? NoContent() : BadRequest("Buyer cannot be updated");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await buyersService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound($"Buyer with id:{id} not found");
    }
}
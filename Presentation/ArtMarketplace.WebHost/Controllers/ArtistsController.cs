using ArtMarketplace.WebHost.Requests.Artist;
using ArtMarketplace.WebHost.Responses.Artist;
using AutoMapper;
using Marketplace.Application.Models.Artist;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class ArtistsController(
    IArtistsApplicationService artistsService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ArtistShortResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var artists = await artistsService.GetAllAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<ArtistShortResponse>>(artists));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ArtistDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var artist = await artistsService.GetByIdAsync(id, cancellationToken);
        if (artist is null)
            return NotFound($"Artist with id:{id} not found");

        return Ok(mapper.Map<ArtistDetailedResponse>(artist));
    }

    [HttpGet("by-email")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ArtistDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var artist = await artistsService.GetByEmailAsync(email, cancellationToken);
        if (artist is null)
            return NotFound($"Artist with email:{email} not found");

        return Ok(mapper.Map<ArtistDetailedResponse>(artist));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ArtistDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateArtistRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<CreateArtistModel>(request);
        var created = await artistsService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Artist cannot be created");

        var response = mapper.Map<ArtistDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Update(Guid id, UpdateArtistRequest request, CancellationToken cancellationToken)
    {
        var existing = await artistsService.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return NotFound($"Artist with id:{id} not found");

        var updatedModel = existing with { Username = request.Username };
        var updated = await artistsService.UpdateAsync(updatedModel, cancellationToken);
        return updated ? NoContent() : BadRequest("Artist cannot be updated");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await artistsService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound($"Artist with id:{id} not found");
    }
}
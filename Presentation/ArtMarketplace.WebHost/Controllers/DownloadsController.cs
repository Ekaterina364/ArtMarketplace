using ArtMarketplace.WebHost.Requests.Download;
using ArtMarketplace.WebHost.Responses.Download;
using AutoMapper;
using Marketplace.Application.Models.Download;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class DownloadsController(
    IDownloadsApplicationService downloadsService,
    IMapper mapper) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DownloadDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var download = await downloadsService.GetByIdAsync(id, cancellationToken);
        if (download is null)
            return NotFound($"Download with id:{id} not found");

        return Ok(mapper.Map<DownloadDetailedResponse>(download));
    }

    [HttpGet("by-purchase/{purchaseId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<DownloadDetailedResponse>))]
    public async Task<IActionResult> GetByPurchaseId(Guid purchaseId, CancellationToken cancellationToken)
    {
        var downloads = await downloadsService.GetByPurchaseIdAsync(purchaseId, cancellationToken);
        return Ok(mapper.Map<IEnumerable<DownloadDetailedResponse>>(downloads));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(DownloadDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateDownloadRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<CreateDownloadModel>(request);
        var created = await downloadsService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Download cannot be created");

        var response = mapper.Map<DownloadDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }
}
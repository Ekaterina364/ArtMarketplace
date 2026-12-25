using ArtMarketplace.WebHost.Requests.Purchase;
using ArtMarketplace.WebHost.Responses.Purchase;
using AutoMapper;
using Marketplace.Application.Models.Purchase;
using Marketplace.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ArtMarketplace.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class PurchasesController(
    IPurchasesApplicationService purchasesService,
    IMapper mapper) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PurchaseDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var purchase = await purchasesService.GetByIdAsync(id, cancellationToken);
        if (purchase is null)
            return NotFound($"Purchase with id:{id} not found");

        return Ok(mapper.Map<PurchaseDetailedResponse>(purchase));
    }

    [HttpGet("by-buyer/{buyerId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PurchaseShortResponse>))]
    public async Task<IActionResult> GetByBuyerId(Guid buyerId, CancellationToken cancellationToken)
    {
        var purchases = await purchasesService.GetByBuyerIdAsync(buyerId, cancellationToken);
        return Ok(mapper.Map<IEnumerable<PurchaseShortResponse>>(purchases));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PurchaseDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        var model = mapper.Map<CreatePurchaseModel>(request);
        var created = await purchasesService.CreateAsync(model, cancellationToken);
        if (created is null)
            return BadRequest("Purchase cannot be created");

        var response = mapper.Map<PurchaseDetailedResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPost("{id:guid}/pay")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> MarkAsPaid(Guid id, CancellationToken cancellationToken)
    {
        var paid = await purchasesService.MarkAsPaidAsync(id, cancellationToken);
        return paid ? Ok() : NotFound($"Purchase with id:{id} not found");
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var canceled = await purchasesService.CancelAsync(id, cancellationToken);
        return canceled ? Ok() : NotFound($"Purchase with id:{id} not found");
    }
}
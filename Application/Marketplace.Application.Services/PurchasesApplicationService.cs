using AutoMapper;
using Marketplace.Application.Models.Purchase;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Interfaces.Repositories;

namespace Marketplace.Application.Services;
public class PurchasesApplicationService(
    IPurchaseRepository purchaseRepository,
    IBuyerRepository buyerRepository,
    IProductRepository productRepository,
    IMapper mapper) : IPurchasesApplicationService
{
    public async Task<PurchaseModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var purchase = await purchaseRepository.GetByIdAsync(id, cancellationToken);
        return purchase is null ? null : mapper.Map<PurchaseModel>(purchase);
    }

    public async Task<IEnumerable<PurchaseModel>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken)
        => (await purchaseRepository.GetByBuyerIdAsync(buyerId, cancellationToken))
            .Select(mapper.Map<PurchaseModel>);

    public async Task<IEnumerable<PurchaseModel>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
        => (await purchaseRepository.GetByProductIdAsync(productId, cancellationToken))
            .Select(mapper.Map<PurchaseModel>);

    public async Task<IEnumerable<PurchaseModel>> GetPaidByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken)
        => (await purchaseRepository.GetPaidPurchasesByBuyerIdAsync(buyerId, cancellationToken))
            .Select(mapper.Map<PurchaseModel>);

    public async Task<PurchaseModel?> CreateAsync(CreatePurchaseModel purchaseInformation, CancellationToken cancellationToken)
    {
        var buyer = await buyerRepository.GetByIdAsync(purchaseInformation.BuyerId, cancellationToken);
        var product = await productRepository.GetByIdAsync(purchaseInformation.ProductId, cancellationToken);
        if (buyer is null || product is null || product.Price is null)
            return null;

        if (product.Status != ProductStatus.Completed)
            return null;

        var purchase = buyer.PurchaseProduct(product, product.Price);
        var created = await purchaseRepository.AddAsync(purchase, cancellationToken);
        return created is null ? null : mapper.Map<PurchaseModel>(created);
    }

    public async Task<bool> MarkAsPaidAsync(Guid purchaseId, CancellationToken cancellationToken)
    {
        var purchase = await purchaseRepository.GetByIdAsync(purchaseId, cancellationToken);
        if (purchase is null)
            return false;

        if (!purchase.MarkAsPaid())
            return true;

        return await purchaseRepository.UpdateAsync(purchase, cancellationToken);
    }

    public async Task<bool> CancelAsync(Guid purchaseId, CancellationToken cancellationToken)
    {
        var purchase = await purchaseRepository.GetByIdAsync(purchaseId, cancellationToken);
        if (purchase is null)
            return false;

        if (!purchase.Cancel())
            return true;

        return await purchaseRepository.UpdateAsync(purchase, cancellationToken);
    }
}
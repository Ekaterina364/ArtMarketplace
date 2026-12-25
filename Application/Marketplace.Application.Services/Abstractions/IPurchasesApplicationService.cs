using Marketplace.Application.Models.Purchase;

namespace Marketplace.Application.Services.Abstractions;
public interface IPurchasesApplicationService
{
    Task<PurchaseModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<PurchaseModel>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken);
    Task<IEnumerable<PurchaseModel>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);
    Task<IEnumerable<PurchaseModel>> GetPaidByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken);
    Task<PurchaseModel?> CreateAsync(CreatePurchaseModel purchaseInformation, CancellationToken cancellationToken);
    Task<bool> MarkAsPaidAsync(Guid purchaseId, CancellationToken cancellationToken);
    Task<bool> CancelAsync(Guid purchaseId, CancellationToken cancellationToken);
}
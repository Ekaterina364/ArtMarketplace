using Marketplace.Domain.Enums;

namespace ArtMarketplace.WebHost.Responses.Purchase;
public record class PurchaseDetailedResponse(
    Guid Id,
    Guid BuyerId,
    Guid ProductId,
    decimal PurchasePrice,
    PurchaseStatus Status,
    DateTime PurchasedAt,
    int DownloadsCount);
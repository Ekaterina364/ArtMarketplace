using Marketplace.Domain.Enums;

namespace ArtMarketplace.WebHost.Responses.Purchase;
public record class PurchaseShortResponse(
    Guid Id,
    PurchaseStatus Status,
    decimal PurchasePrice);
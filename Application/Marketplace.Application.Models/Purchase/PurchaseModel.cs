using Marketplace.Application.Models.Base;
using Marketplace.Domain.Enums;

namespace Marketplace.Application.Models.Purchase;
public record class PurchaseModel(
    Guid Id,
    Guid BuyerId,
    Guid ProductId,
    decimal PurchasePrice,
    PurchaseStatus Status,
    DateTime PurchasedAt,
    int DownloadsCount) : IModel<Guid>;
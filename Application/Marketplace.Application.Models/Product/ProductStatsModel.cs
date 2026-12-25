namespace Marketplace.Application.Models.Product;
public record class ProductStatsModel(
    Guid ProductId,
    int ViewsCount,
    int PurchasesCount,
    int PaidPurchasesCount,
    int DownloadsCount);
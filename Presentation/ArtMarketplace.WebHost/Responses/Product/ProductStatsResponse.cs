namespace ArtMarketplace.WebHost.Responses.Product;
public record class ProductStatsResponse(
    Guid ProductId,
    int ViewsCount,
    int PurchasesCount,
    int PaidPurchasesCount,
    int DownloadsCount);
namespace ArtMarketplace.WebHost.Requests.Purchase;
public record class CreatePurchaseRequest(
    Guid BuyerId,
    Guid ProductId);
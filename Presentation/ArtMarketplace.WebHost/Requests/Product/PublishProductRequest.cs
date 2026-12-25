namespace ArtMarketplace.WebHost.Requests.Product;
public record class PublishProductRequest(
    Guid ArtistId,
    Guid ProductId);
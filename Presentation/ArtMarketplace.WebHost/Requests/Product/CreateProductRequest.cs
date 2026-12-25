namespace ArtMarketplace.WebHost.Requests.Product;
public record class CreateProductRequest(
    Guid ArtistId,
    Guid CategoryId,
    string Title,
    string? Description);
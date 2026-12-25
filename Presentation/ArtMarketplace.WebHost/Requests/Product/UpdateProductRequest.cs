namespace ArtMarketplace.WebHost.Requests.Product;
public record class UpdateProductRequest(
    Guid ArtistId,
    string Title,
    string? Description,
    decimal? Price,
    string? FileUrl);
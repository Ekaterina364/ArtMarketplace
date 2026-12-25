using Marketplace.Domain.Enums;

namespace ArtMarketplace.WebHost.Responses.Product;
public record class ProductDetailedResponse(
    Guid Id,
    Guid ArtistId,
    string ArtistUsername,
    Guid CategoryId,
    string CategoryName,
    string Title,
    string? Description,
    ProductStatus Status,
    int ViewsCount,
    DateTime CreatedAt,
    DateTime LastModifiedAt,
    decimal? Price,
    string? FileUrl);
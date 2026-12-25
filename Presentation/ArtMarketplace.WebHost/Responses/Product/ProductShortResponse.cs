using Marketplace.Domain.Enums;

namespace ArtMarketplace.WebHost.Responses.Product;
public record class ProductShortResponse(
    Guid Id,
    string Title,
    ProductStatus Status,
    decimal? Price);
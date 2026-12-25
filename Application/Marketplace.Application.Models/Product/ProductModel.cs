using Marketplace.Application.Models.Base;
using Marketplace.Domain.Enums;

namespace Marketplace.Application.Models.Product;
public record class ProductModel(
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
    string? FileUrl) : IModel<Guid>;
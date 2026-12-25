using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Product;
public record class CreateProductModel(
    Guid ArtistId,
    Guid CategoryId,
    string Title,
    string? Description) : ICreateModel;
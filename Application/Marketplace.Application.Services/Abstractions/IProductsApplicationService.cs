using Marketplace.Application.Models.Product;

namespace Marketplace.Application.Services.Abstractions;
public interface IProductsApplicationService
{
    Task<ProductModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<ProductModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<IEnumerable<ProductModel>> GetPublishedAsync(CancellationToken cancellationToken );
    Task<IEnumerable<ProductModel>> GetByArtistIdAsync(Guid artistId, CancellationToken cancellationToken);
    Task<ProductModel?> CreateAsync(CreateProductModel productInformation, CancellationToken cancellationToken);
    Task<bool> PublishAsync(Guid artistId, Guid productId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid artistId, Guid productId, CancellationToken cancellationToken);

    Task<IEnumerable<ProductModel>> SearchAsync(
    string? search,
    Guid? categoryId,
    Guid? artistId,
    bool onlyPublished,
    CancellationToken cancellationToken);

    Task<bool> UpdateAsync(
        Guid artistId,
        Guid productId,
        string title,
        string? description,
        decimal? price,
        string? fileUrl,
        CancellationToken cancellationToken);

    Task<ProductStatsModel?> GetStatsAsync(Guid productId, CancellationToken cancellationToken);
}
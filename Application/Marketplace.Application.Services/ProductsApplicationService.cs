using AutoMapper;
using Marketplace.Application.Models.Product;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;

namespace Marketplace.Application.Services;

public sealed class ProductsApplicationService(
    IProductRepository productRepository,
    IArtistRepository artistRepository,
    ICategoryRepository categoryRepository,
    IPurchaseRepository purchaseRepository,
    IDownloadRepository downloadRepository,
    IMapper mapper) : IProductsApplicationService
{
    public async Task<IEnumerable<ProductModel>> GetAllAsync(CancellationToken cancellationToken)
        => (await productRepository.GetAllAsync(cancellationToken)).Select(ToModel);

    public async Task<IEnumerable<ProductModel>> GetPublishedAsync(CancellationToken cancellationToken)
        => (await productRepository.GetPublishedProductsAsync(cancellationToken)).Select(ToModel);

    public async Task<ProductModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        var viewsBefore = product.ViewsCount;
        product.IncrementViews();
        if (product.ViewsCount != viewsBefore)
            await productRepository.UpdateAsync(product, cancellationToken);

        return ToModel(product);
    }

    public async Task<IEnumerable<ProductModel>> GetByArtistIdAsync(Guid artistId, CancellationToken cancellationToken)
        => (await productRepository.GetByArtistIdAsync(artistId, cancellationToken)).Select(ToModel);

    public async Task<IEnumerable<ProductModel>> SearchAsync(
        string? search,
        Guid? categoryId,
        Guid? artistId,
        bool onlyPublished,
        CancellationToken cancellationToken)
    {
        var products = onlyPublished
            ? await productRepository.GetPublishedProductsAsync(cancellationToken)
            : await productRepository.GetAllAsync(cancellationToken);

        var query = products.AsEnumerable();

        if (categoryId.HasValue)
            query = query.Where(p => p.Category?.Id == categoryId.Value);

        if (artistId.HasValue)
            query = query.Where(p => p.Artist?.Id == artistId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Title.Value.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (p.Description is not null &&
                 p.Description.Value.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        return query.Select(ToModel);
    }

    public async Task<ProductModel?> CreateAsync(CreateProductModel productInformation, CancellationToken cancellationToken)
    {
        var artist = await artistRepository.GetByIdAsync(productInformation.ArtistId, cancellationToken);
        if (artist is null) return null;

        var category = await categoryRepository.GetByIdAsync(productInformation.CategoryId, cancellationToken);
        if (category is null) return null;

        var title = new ProductTitle(productInformation.Title);
        var description = string.IsNullOrWhiteSpace(productInformation.Description)
            ? null
            : new ProductDescription(productInformation.Description);

        var product = artist.CreateProduct(category, title, description);
        var created = await productRepository.AddAsync(product, cancellationToken);
        if (created is null) return null;

        return ToModel(created, artist, category);
    }

    public async Task<bool> UpdateAsync(
        Guid artistId,
        Guid productId,
        string title,
        string? description,
        decimal? price,
        string? fileUrl,
        CancellationToken cancellationToken)
    {
        var artist = await artistRepository.GetByIdAsync(artistId, cancellationToken);
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (artist is null || product is null) return false;

        var newTitle = new ProductTitle(title);
        var newDescription = string.IsNullOrWhiteSpace(description)
            ? null
            : new ProductDescription(description);
        var newPrice = price.HasValue ? new Price(price.Value) : null;
        var newFileUrl = string.IsNullOrWhiteSpace(fileUrl) ? null : new FileUrl(fileUrl);

        var edited = artist.EditProduct(product, newTitle, newDescription, newPrice, newFileUrl);
        if (edited)
            await productRepository.UpdateAsync(product, cancellationToken);

        return edited;
    }

    public async Task<bool> PublishAsync(Guid artistId, Guid productId, CancellationToken cancellationToken)
    {
        var artist = await artistRepository.GetByIdAsync(artistId, cancellationToken);
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (artist is null || product is null) return false;

        artist.PublishProduct(product);
        return await productRepository.UpdateAsync(product, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid artistId, Guid productId, CancellationToken cancellationToken)
    {
        var artist = await artistRepository.GetByIdAsync(artistId, cancellationToken);
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (artist is null || product is null) return false;

        artist.DeleteProduct(product);
        return await productRepository.DeleteAsync(product, cancellationToken);
    }

    public async Task<ProductStatsModel?> GetStatsAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null) return null;

        var purchases = (await purchaseRepository.GetByProductIdAsync(productId, cancellationToken)).ToList();
        var paidCount = purchases.Count(p => p.Status == PurchaseStatus.Paid);

        var downloadsCount = 0;
        foreach (var purchase in purchases)
        {
            var downloads = await downloadRepository.GetByPurchaseIdAsync(purchase.Id, cancellationToken);
            downloadsCount += downloads.Count;
        }

        return new ProductStatsModel(
            ProductId: product.Id,
            ViewsCount: product.ViewsCount,
            PurchasesCount: purchases.Count,
            PaidPurchasesCount: paidCount,
            DownloadsCount: downloadsCount);
    }

    private static ProductModel ToModel(Product product)
        => ToModel(product, product.Artist, product.Category);

    private static ProductModel ToModel(Product product, Artist? artist, Category? category)
        => new(
            product.Id,
            artist?.Id ?? Guid.Empty,
            artist?.Username.Value ?? string.Empty,
            category?.Id ?? Guid.Empty,
            category?.Name.Value ?? string.Empty,
            product.Title.Value,
            product.Description?.Value,
            product.Status,
            product.ViewsCount,
            product.CreatedAt,
            product.LastModifiedAt,
            product.Price?.Value,
            product.FileUrl?.Value);
}
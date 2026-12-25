using Marketplace.Domain.Entities;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfProductRepository(ApplicationDbContext context)
    : EfRepository<Product, Guid>(context), IProductRepository
{
    private readonly DbSet<Product> _products = context.Set<Product>();

    public override Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _products
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetByArtistIdAsync(Guid artistId, CancellationToken cancellationToken)
        => await _products
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .Where(x => x.Artist.Id == artistId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetPublishedProductsAsync(CancellationToken cancellationToken)
        => await _products
            .Include(x => x.Artist)
            .Include(x => x.Category)
            .Where(x => x.Status == ProductStatus.Completed)
            .ToListAsync(cancellationToken);
}
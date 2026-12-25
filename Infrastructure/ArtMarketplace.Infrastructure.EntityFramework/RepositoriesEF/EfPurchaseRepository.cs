using Marketplace.Domain.Entities;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfPurchaseRepository(ApplicationDbContext context)
    : EfRepository<Purchase, Guid>(context), IPurchaseRepository
{
    private readonly DbSet<Purchase> _purchases = context.Set<Purchase>();

    public override Task<Purchase?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _purchases
            .Include(x => x.Buyer)
            .Include(x => x.Product)
            .Include("_downloads")
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Purchase>> GetByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken)
        => await _purchases
            .Include(x => x.Buyer)
            .Include(x => x.Product)
            .Where(x => x.Buyer.Id == buyerId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Purchase>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
        => await _purchases
            .Include(x => x.Buyer)
            .Include(x => x.Product)
            .Where(x => x.Product.Id == productId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Purchase>> GetPaidPurchasesByBuyerIdAsync(Guid buyerId, CancellationToken cancellationToken)
        => await _purchases
            .Include(x => x.Buyer)
            .Include(x => x.Product)
            .Where(x => x.Buyer.Id == buyerId && x.Status == PurchaseStatus.Paid)
            .ToListAsync(cancellationToken);
}
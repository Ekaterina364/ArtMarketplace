using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfDownloadRepository(ApplicationDbContext context)
    : EfRepository<Download, Guid>(context), IDownloadRepository
{
    private readonly DbSet<Download> _downloads = context.Set<Download>();

    public async Task<IReadOnlyList<Download>> GetByPurchaseIdAsync(Guid purchaseId, CancellationToken cancellationToken)
        => await _downloads
            .Include(x => x.Purchase)
            .Where(x => x.Purchase.Id == purchaseId)
            .ToListAsync(cancellationToken);
}
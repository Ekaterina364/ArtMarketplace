using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfBuyerRepository(ApplicationDbContext context)
    : EfRepository<Buyer, Guid>(context), IBuyerRepository
{
    private readonly DbSet<Buyer> _buyers = context.Set<Buyer>();

    public override Task<Buyer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _buyers
            .Include("_purchases")
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Buyer?> GetByEmailAsync(Email email, CancellationToken cancellationToken)
        => _buyers
            .Include("_purchases")
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
}
using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfArtistRepository(ApplicationDbContext context)
    : EfRepository<Artist, Guid>(context), IArtistRepository
{
    private readonly DbSet<Artist> _artists = context.Set<Artist>();

    public override Task<Artist?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _artists
            .Include("_products")
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Artist?> GetByEmailAsync(Email email, CancellationToken cancellationToken)
    => _artists
        .Include("_products")
        .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
}
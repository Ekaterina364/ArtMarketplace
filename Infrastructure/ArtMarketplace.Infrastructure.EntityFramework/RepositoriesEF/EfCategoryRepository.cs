using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ArtMarketplace.Infrastructure.EntityFramework.RepositoriesEF;
public class EfCategoryRepository(ApplicationDbContext context)
    : EfRepository<Category, Guid>(context), ICategoryRepository
{
    private readonly DbSet<Category> _categories = context.Set<Category>();
    public Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var categoryName = new CategoryName(name);
        return _categories
            .FirstOrDefaultAsync(x => EF.Property<CategoryName>(x, "Name") == categoryName, cancellationToken);
    }
}
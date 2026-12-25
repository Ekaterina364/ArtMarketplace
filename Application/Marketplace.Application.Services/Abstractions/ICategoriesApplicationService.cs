using Marketplace.Application.Models.Category;

namespace Marketplace.Application.Services.Abstractions;
public interface ICategoriesApplicationService
{
    Task<CategoryModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<CategoryModel?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<CategoryModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<CategoryModel?> CreateAsync(CreateCategoryModel categoryInformation, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(CategoryModel category, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
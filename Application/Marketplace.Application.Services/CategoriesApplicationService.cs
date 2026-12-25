using AutoMapper;
using Marketplace.Application.Models.Category;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;

namespace Marketplace.Application.Services;
public class CategoriesApplicationService(
    ICategoryRepository repository,
    IMapper mapper) : ICategoriesApplicationService
{
    public async Task<CategoryModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        return category is null ? null : mapper.Map<CategoryModel>(category);
    }

    public async Task<CategoryModel?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var category = await repository.GetByNameAsync(name, cancellationToken);
        return category is null ? null : mapper.Map<CategoryModel>(category);
    }

    public async Task<IEnumerable<CategoryModel>> GetAllAsync(CancellationToken cancellationToken)
        => (await repository.GetAllAsync(cancellationToken, asNoTracking: true))
            .Select(mapper.Map<CategoryModel>);

    public async Task<CategoryModel?> CreateAsync(CreateCategoryModel categoryInformation, CancellationToken cancellationToken)
    {
        if (await repository.GetByNameAsync(categoryInformation.Name, cancellationToken) is not null)
            return null;

        var category = new Category(
            Guid.NewGuid(),
            new CategoryName(categoryInformation.Name),
            categoryInformation.Description is null ? null : new CategoryDescription(categoryInformation.Description));

        var created = await repository.AddAsync(category, cancellationToken);
        return created is null ? null : mapper.Map<CategoryModel>(created);
    }

    public async Task<bool> UpdateAsync(CategoryModel category, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(category.Id, cancellationToken);
        if (entity is null)
            return false;

        var nameChanged = entity.UpdateName(new CategoryName(category.Name));
        var descChanged = entity.UpdateDescription(
            category.Description is null ? null : new CategoryDescription(category.Description));

        return !(nameChanged || descChanged) || await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        return entity is not null && await repository.DeleteAsync(entity, cancellationToken);
    }
}
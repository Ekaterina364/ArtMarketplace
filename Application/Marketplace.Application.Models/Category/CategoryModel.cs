using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Category;
public record class CategoryModel(
    Guid Id,
    string Name,
    string? Description) : IModel<Guid>;

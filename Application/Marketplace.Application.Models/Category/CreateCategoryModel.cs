using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Category;
public record class CreateCategoryModel(
    string Name,
    string? Description) : ICreateModel;
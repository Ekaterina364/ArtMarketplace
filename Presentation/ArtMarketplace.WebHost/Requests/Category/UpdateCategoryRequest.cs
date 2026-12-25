namespace ArtMarketplace.WebHost.Requests.Category;
public record class UpdateCategoryRequest(
    Guid Id,
    string Name,
    string? Description);
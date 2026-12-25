namespace ArtMarketplace.WebHost.Requests.Category;
public record class CreateCategoryRequest(
    string Name,
    string? Description);
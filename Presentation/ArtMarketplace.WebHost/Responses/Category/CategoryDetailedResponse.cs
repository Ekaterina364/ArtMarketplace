namespace ArtMarketplace.WebHost.Responses.Category;
public record class CategoryDetailedResponse(
    Guid Id,
    string Name,
    string? Description);
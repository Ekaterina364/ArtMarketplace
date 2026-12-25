namespace ArtMarketplace.WebHost.Responses.Artist;
public record class ArtistDetailedResponse(
    Guid Id,
    string Username,
    string Email,
    DateTime CreatedAt);
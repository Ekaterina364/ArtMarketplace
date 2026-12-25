namespace ArtMarketplace.WebHost.Requests.Artist;
public record class UpdateArtistRequest(
    Guid Id,
    string Username);
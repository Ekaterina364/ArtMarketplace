namespace ArtMarketplace.WebHost.Requests.Artist;
public record class CreateArtistRequest(
    string Username,
    string Email);
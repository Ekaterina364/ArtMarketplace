namespace ArtMarketplace.WebHost.Requests.Buyer;
public record class UpdateBuyerRequest(
    Guid Id,
    string Username);
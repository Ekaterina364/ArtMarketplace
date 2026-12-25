namespace ArtMarketplace.WebHost.Requests.Buyer;
public record class CreateBuyerRequest(
    string Username,
    string Email);
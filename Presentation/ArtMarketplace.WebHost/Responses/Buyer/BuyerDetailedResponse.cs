namespace ArtMarketplace.WebHost.Responses.Buyer;
public record class BuyerDetailedResponse(
    Guid Id,
    string Username,
    string Email,
    DateTime RegisteredAt);
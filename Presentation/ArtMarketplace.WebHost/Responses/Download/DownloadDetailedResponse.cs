namespace ArtMarketplace.WebHost.Responses.Download;
public record class DownloadDetailedResponse(
    Guid Id,
    Guid PurchaseId,
    DateTime DownloadedAt);
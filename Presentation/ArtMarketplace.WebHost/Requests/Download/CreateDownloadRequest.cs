namespace ArtMarketplace.WebHost.Requests.Download;
public record class CreateDownloadRequest(
    Guid PurchaseId);
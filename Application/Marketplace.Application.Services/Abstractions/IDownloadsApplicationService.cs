using Marketplace.Application.Models.Download;

namespace Marketplace.Application.Services.Abstractions;
public interface IDownloadsApplicationService
{
    Task<DownloadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<DownloadModel>> GetByPurchaseIdAsync(Guid purchaseId, CancellationToken cancellationToken);
    Task<DownloadModel?> CreateAsync(CreateDownloadModel downloadInformation, CancellationToken cancellationToken);
}
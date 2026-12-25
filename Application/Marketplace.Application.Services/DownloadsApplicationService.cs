using AutoMapper;
using Marketplace.Application.Models.Download;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Interfaces.Repositories;

namespace Marketplace.Application.Services;
public class DownloadsApplicationService(
    IDownloadRepository downloadRepository,
    IPurchaseRepository purchaseRepository,
    IMapper mapper) : IDownloadsApplicationService
{
    public async Task<DownloadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var download = await downloadRepository.GetByIdAsync(id, cancellationToken);
        return download is null ? null : mapper.Map<DownloadModel>(download);
    }

    public async Task<IEnumerable<DownloadModel>> GetByPurchaseIdAsync(Guid purchaseId, CancellationToken cancellationToken)
        => (await downloadRepository.GetByPurchaseIdAsync(purchaseId, cancellationToken))
            .Select(mapper.Map<DownloadModel>);

    public async Task<DownloadModel?> CreateAsync(CreateDownloadModel downloadInformation, CancellationToken cancellationToken)
    {
        var purchase = await purchaseRepository.GetByIdAsync(downloadInformation.PurchaseId, cancellationToken);
        if (purchase is null)
            return null;

        if (purchase.Status != PurchaseStatus.Paid)
            throw new InvalidOperationException("Cannot download a product for an unpaid purchase.");

        var download = purchase.CreateDownload();
        var created = await downloadRepository.AddAsync(download, cancellationToken);
        return created is null ? null : mapper.Map<DownloadModel>(created);
    }
}
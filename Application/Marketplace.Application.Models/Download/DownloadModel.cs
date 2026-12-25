using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Download;
public record class DownloadModel(
    Guid Id,
    Guid PurchaseId,
    DateTime DownloadedAt) : IModel<Guid>;

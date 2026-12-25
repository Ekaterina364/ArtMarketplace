using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Download;
public record class CreateDownloadModel(
    Guid PurchaseId) : ICreateModel;
using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Purchase;
public record class CreatePurchaseModel(
    Guid BuyerId,
    Guid ProductId) : ICreateModel;
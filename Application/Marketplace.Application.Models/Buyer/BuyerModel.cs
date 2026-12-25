using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Buyer;
public record class BuyerModel(
    Guid Id,
    string Username,
    string Email,
    DateTime RegisteredAt) : IModel<Guid>;

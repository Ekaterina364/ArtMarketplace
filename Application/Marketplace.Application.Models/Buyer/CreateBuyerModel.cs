using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Buyer;
public record class CreateBuyerModel(
    string Username,
    string Email) : ICreateModel;
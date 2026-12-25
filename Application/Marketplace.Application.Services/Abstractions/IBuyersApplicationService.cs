using Marketplace.Application.Models.Buyer;

namespace Marketplace.Application.Services.Abstractions;
public interface IBuyersApplicationService
{
    Task<BuyerModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<BuyerModel?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<IEnumerable<BuyerModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<BuyerModel?> CreateAsync(CreateBuyerModel buyerInformation, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(BuyerModel buyer, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
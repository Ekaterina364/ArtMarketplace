using AutoMapper;
using Marketplace.Application.Models.Buyer;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;

namespace Marketplace.Application.Services;
public class BuyersApplicationService(
    IBuyerRepository repository,
    IMapper mapper) : IBuyersApplicationService
{
    public async Task<BuyerModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var buyer = await repository.GetByIdAsync(id, cancellationToken);
        return buyer is null ? null : mapper.Map<BuyerModel>(buyer);
    }

    public async Task<BuyerModel?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var buyer = await repository.GetByEmailAsync(new Email(email), cancellationToken);
        return buyer is null ? null : mapper.Map<BuyerModel>(buyer);
    }

    public async Task<IEnumerable<BuyerModel>> GetAllAsync(CancellationToken cancellationToken)
        => (await repository.GetAllAsync(cancellationToken, asNoTracking: true))
            .Select(mapper.Map<BuyerModel>);

    public async Task<BuyerModel?> CreateAsync(CreateBuyerModel buyerInformation, CancellationToken cancellationToken)
    {
        var email = new Email(buyerInformation.Email);
        if (await repository.GetByEmailAsync(email, cancellationToken) is not null)
            return null;

        var buyer = new Buyer(Guid.NewGuid(), new Username(buyerInformation.Username), email);
        var created = await repository.AddAsync(buyer, cancellationToken);
        return created is null ? null : mapper.Map<BuyerModel>(created);
    }

    public async Task<bool> UpdateAsync(BuyerModel buyer, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(buyer.Id, cancellationToken);
        if (entity is null)
            return false;

        var changed = entity.ChangeUsername(new Username(buyer.Username));
        return !changed || await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        return entity is not null && await repository.DeleteAsync(entity, cancellationToken);
    }
}
using AutoMapper;
using Marketplace.Application.Models.Artist;
using Marketplace.Application.Services.Abstractions;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Interfaces.Repositories;
using Marketplace.ValueObjects;

namespace Marketplace.Application.Services;
public class ArtistsApplicationService(
    IArtistRepository repository,
    IMapper mapper) : IArtistsApplicationService
{
    public async Task<ArtistModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var artist = await repository.GetByIdAsync(id, cancellationToken);
        return artist is null ? null : mapper.Map<ArtistModel>(artist);
    }

    public async Task<ArtistModel?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var artist = await repository.GetByEmailAsync(new Email(email), cancellationToken);
        return artist is null ? null : mapper.Map<ArtistModel>(artist);
    }

    public async Task<IEnumerable<ArtistModel>> GetAllAsync(CancellationToken cancellationToken)
        => (await repository.GetAllAsync(cancellationToken, asNoTracking: true))
            .Select(mapper.Map<ArtistModel>);

    public async Task<ArtistModel?> CreateAsync(CreateArtistModel artistInformation, CancellationToken cancellationToken)
    {
        var email = new Email(artistInformation.Email);
        if (await repository.GetByEmailAsync(email, cancellationToken) is not null)
            return null;

        var artist = new Artist(Guid.NewGuid(), new Username(artistInformation.Username), email);
        var created = await repository.AddAsync(artist, cancellationToken);
        return created is null ? null : mapper.Map<ArtistModel>(created);
    }

    public async Task<bool> UpdateAsync(ArtistModel artist, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(artist.Id, cancellationToken);
        if (entity is null)
            return false;

        var changed = entity.ChangeUsername(new Username(artist.Username));
        return !changed || await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        return entity is not null && await repository.DeleteAsync(entity, cancellationToken);
    }
}
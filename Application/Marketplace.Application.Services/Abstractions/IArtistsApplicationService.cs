using Marketplace.Application.Models.Artist;

namespace Marketplace.Application.Services.Abstractions;
public interface IArtistsApplicationService
{
    Task<ArtistModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ArtistModel?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<IEnumerable<ArtistModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<ArtistModel?> CreateAsync(CreateArtistModel artistInformation, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(ArtistModel artist, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
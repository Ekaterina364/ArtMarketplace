using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Artist;
public record class ArtistModel(
    Guid Id,
    string Username,
    string Email,
    DateTime CreatedAt) : IModel<Guid>;

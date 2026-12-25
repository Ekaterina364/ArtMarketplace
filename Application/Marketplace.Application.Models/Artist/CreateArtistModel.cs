using Marketplace.Application.Models.Base;

namespace Marketplace.Application.Models.Artist;
public record class CreateArtistModel(
    string Username,
    string Email) : ICreateModel;
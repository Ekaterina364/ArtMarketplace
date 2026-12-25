using ArtMarketplace.WebHost.Requests.Artist;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Artist;
public class UpdateArtistValidator : AbstractValidator<UpdateArtistRequest>
{
    public UpdateArtistValidator()
    {
        RuleFor(x => x.Id)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.Username)
            .SetValidator(new UsernamePresentationValidator());
    }
}
using ArtMarketplace.WebHost.Requests.Artist;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Artist;
public class CreateArtistValidator : AbstractValidator<CreateArtistRequest>
{
    public CreateArtistValidator()
    {
        RuleFor(x => x.Username)
            .SetValidator(new UsernamePresentationValidator());

        RuleFor(x => x.Email)
            .SetValidator(new EmailPresentationValidator());
    }
}
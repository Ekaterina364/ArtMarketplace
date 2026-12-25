using ArtMarketplace.WebHost.Requests.Buyer;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Buyer;
public class UpdateBuyerValidator : AbstractValidator<UpdateBuyerRequest>
{
    public UpdateBuyerValidator()
    {
        RuleFor(x => x.Id)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.Username)
            .SetValidator(new UsernamePresentationValidator());
    }
}
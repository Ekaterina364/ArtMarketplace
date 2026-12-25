using ArtMarketplace.WebHost.Requests.Buyer;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Buyer;
public class CreateBuyerValidator : AbstractValidator<CreateBuyerRequest>
{
    public CreateBuyerValidator()
    {
        RuleFor(x => x.Username)
            .SetValidator(new UsernamePresentationValidator());

        RuleFor(x => x.Email)
            .SetValidator(new EmailPresentationValidator());
    }
}
using ArtMarketplace.WebHost.Requests.Purchase;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Purchase;
public class CreatePurchaseValidator : AbstractValidator<CreatePurchaseRequest>
{
    public CreatePurchaseValidator()
    {
        RuleFor(x => x.BuyerId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.ProductId)
            .SetValidator(new GuidPresentationValidator());
    }
}

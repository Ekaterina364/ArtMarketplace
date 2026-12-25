using ArtMarketplace.WebHost.Requests.Product;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Product;
public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.ArtistId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.Title)
            .SetValidator(new TitlePresentationValidator());

        RuleFor(x => x.Description)
            .SetValidator(new DescriptionPresentationValidator());

        RuleFor(x => x.Price)
            .SetValidator(new PricePresentationValidator());

        RuleFor(x => x.FileUrl)
            .SetValidator(new UrlPresentationValidator());
    }
}
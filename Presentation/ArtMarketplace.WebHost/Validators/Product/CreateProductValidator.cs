using ArtMarketplace.WebHost.Requests.Product;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Product;
public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.ArtistId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.CategoryId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.Title)
            .SetValidator(new TitlePresentationValidator());

        RuleFor(x => x.Description)
            .SetValidator(new DescriptionPresentationValidator());
    }
}
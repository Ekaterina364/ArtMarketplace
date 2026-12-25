using ArtMarketplace.WebHost.Requests.Product;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Product;
public class PublishProductValidator : AbstractValidator<PublishProductRequest>
{
    public PublishProductValidator()
    {
        RuleFor(x => x.ArtistId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.ProductId)
            .SetValidator(new GuidPresentationValidator());
    }
}
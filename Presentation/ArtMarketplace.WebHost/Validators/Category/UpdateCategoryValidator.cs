using ArtMarketplace.WebHost.Requests.Category;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Category;
public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Id)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.Name)
            .SetValidator(new TitlePresentationValidator());

        RuleFor(x => x.Description)
            .SetValidator(new DescriptionPresentationValidator());
    }
}
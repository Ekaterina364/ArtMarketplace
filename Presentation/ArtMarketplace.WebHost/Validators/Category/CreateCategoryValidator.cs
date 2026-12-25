using ArtMarketplace.WebHost.Requests.Category;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Category;
public class CreateCategoryValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .SetValidator(new TitlePresentationValidator());

        RuleFor(x => x.Description)
            .SetValidator(new DescriptionPresentationValidator());
    }
}
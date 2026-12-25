using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class DescriptionPresentationValidator : AbstractValidator<string?>
{
    public const int MaxLength = 2000;

    public DescriptionPresentationValidator()
    {
        When(x => x is not null, () =>
        {
            RuleFor(x => x!)
                .MaximumLength(MaxLength);
        });
    }
}

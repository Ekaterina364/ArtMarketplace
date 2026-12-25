using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class TitlePresentationValidator : AbstractValidator<string>
{
    public const int MinLength = 2;
    public const int MaxLength = 150;

    public TitlePresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .MinimumLength(MinLength)
            .MaximumLength(MaxLength);
    }
}

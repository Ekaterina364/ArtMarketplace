using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class UsernamePresentationValidator : AbstractValidator<string>
{
    public const int MinLength = 3;
    public const int MaxLength = 50;

    public UsernamePresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .MinimumLength(MinLength)
            .MaximumLength(MaxLength);
    }
}
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class EmailPresentationValidator : AbstractValidator<string>
{
    public EmailPresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);
    }
}
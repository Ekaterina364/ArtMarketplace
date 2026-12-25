using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class GuidPresentationValidator : AbstractValidator<Guid>
{
    public GuidPresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .WithMessage("Identifier must not be empty.");
    }
}
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class PricePresentationValidator : AbstractValidator<decimal?>
{
    public PricePresentationValidator()
    {
        When(x => x.HasValue, () =>
        {
            RuleFor(x => x!.Value)
                .GreaterThan(0m)
                .PrecisionScale(18, 2, false);
        });
    }
}
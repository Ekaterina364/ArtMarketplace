using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Base;
public class UrlPresentationValidator : AbstractValidator<string?>
{
    public UrlPresentationValidator()
    {
        When(x => !string.IsNullOrWhiteSpace(x), () =>
        {
            RuleFor(x => x!)
                .MaximumLength(1000)
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out var parsed)
                             && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps))
                .WithMessage("File URL must be a valid HTTP or HTTPS URL.");
        });
    }
}
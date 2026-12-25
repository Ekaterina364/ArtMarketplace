using ArtMarketplace.WebHost.Requests.Download;
using ArtMarketplace.WebHost.Validators.Base;
using FluentValidation;

namespace ArtMarketplace.WebHost.Validators.Download;
public class CreateDownloadValidator : AbstractValidator<CreateDownloadRequest>
{
    public CreateDownloadValidator()
    {
        RuleFor(x => x.PurchaseId)
            .SetValidator(new GuidPresentationValidator());
    }
}
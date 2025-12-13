using FluentValidation;
using api.Domain.Dtos.Links;

namespace api.Domain.Validators;

public class CreateLinkRequestValidator : AbstractValidator<CreateLinkRequest>
{
    public CreateLinkRequestValidator()
    {
        RuleFor(x => x.FullLink)
            .NotEmpty().WithMessage("Full Link is required.")
            .MaximumLength(2048).WithMessage("Full Link must not exceed 2048 characters.");
        
        RuleFor(x => x.CustomShortLink)
            .MaximumLength(20).WithMessage("Custom Short Link must not exceed 20 characters.")
            .Matches("^[a-z0-9_-]+$").WithMessage("Custom Short Link can only contain letters, numbers, underscores, and hyphens.")
            .When(x => !string.IsNullOrEmpty(x.CustomShortLink));
    }
}
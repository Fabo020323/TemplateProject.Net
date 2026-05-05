namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.AssignTechnicianToRequestQuote;

using FluentValidation;

public sealed class AssignTechnicianToRequestQuoteValidator:
    AbstractValidator<AssignTechnicianToRequestQuoteCommand>
{
    public AssignTechnicianToRequestQuoteValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
        RuleFor(x => x.ReferenceNumbre)
            .NotEmpty().WithMessage("Reference number is required.");

    }
}
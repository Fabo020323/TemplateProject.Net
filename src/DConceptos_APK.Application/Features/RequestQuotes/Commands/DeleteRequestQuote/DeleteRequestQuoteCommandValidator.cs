namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.DeleteRequestQuote;

using FluentValidation;

/// <summary>
/// Validador para DeleteRequestQuoteCommand.
/// </summary>
public sealed class DeleteRequestQuoteCommandValidator : AbstractValidator<DeleteRequestQuoteCommand>
{
    public DeleteRequestQuoteCommandValidator()
    {
        RuleFor(x => x.RequestQuoteId)
            .NotEmpty()
            .WithMessage("El ID de la solicitud de cotización es requerido");
    }
}

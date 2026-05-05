namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateStateForRequestQuote;

using System.Data;
using FluentValidation;
public class UpdateStateForRequestQuoteValidator: AbstractValidator<UpdateStateForRequestQuoteCommand>
{
    public UpdateStateForRequestQuoteValidator()
    {
        RuleFor(x => x.requestState).IsInEnum().WithMessage("El estado no es válido.");
        RuleFor(x => x.reason).MinimumLength(20).WithMessage("La razón debe exceder los 20 caracteres")
        .When(x => !string.IsNullOrEmpty(x.reason));
        RuleFor(x => x.Id).NotEmpty().WithMessage("El id de la request es requerido");

    }
    
}
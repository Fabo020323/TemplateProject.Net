namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.CreateRequestQuote;

using FluentValidation;
using DConceptos_APK.Domain.Enums;



public sealed class CreateRequestQuoteValidator : AbstractValidator<CreateRequestQuoteCommand>
{
    public CreateRequestQuoteValidator()
    {
       RuleFor(x => x.ReferenceImage)
            .MaximumLength(500).WithMessage("La url de la imagen no se debe exceder de 500 caracteres")
            .When(x => !string.IsNullOrEmpty(x.ReferenceImage));

        RuleFor(x => x.SpecialityToBeHireds)
            .NotEmpty().WithMessage("Debe seleccionar al menos una especialidad");

        RuleFor(x => x.ProjectPhases)
            .NotEmpty().WithMessage("Debe seleccionar al menos una fase del proyecto");

        RuleFor(x => x.Topic)
            .IsInEnum().WithMessage("El tema seleccionado no es válido");

        RuleFor(x => x.Place)
            .IsInEnum().WithMessage("El lugar seleccionado no es válido");

        RuleFor(x => x.Local)
            .IsInEnum().WithMessage("El local seleccionado no es válido");

        RuleFor(x => x.Space)
            .IsInEnum().WithMessage("El espacio seleccionado no es válido");

        RuleFor(x => x.Ubication)
            .IsInEnum().WithMessage("La ubicación seleccionada no es válida");

        // Validar que Space corresponda al Topic
        RuleFor(x => x)
            .Must(x => RequestQuoteEnumExtensions.IsValidSpaceForTopic(x.Topic, x.Space))
            .WithMessage("El rango de espacio seleccionado no corresponde al tema del proyecto")
            .WithName("Space");

        // Validar que Local corresponda al Topic
        RuleFor(x => x)
            .Must(x => RequestQuoteEnumExtensions.IsValidLocalForTopic(x.Topic, x.Local))
            .WithMessage("El rango de locales seleccionado no corresponde al tema del proyecto")
            .WithName("Local");
    }
}
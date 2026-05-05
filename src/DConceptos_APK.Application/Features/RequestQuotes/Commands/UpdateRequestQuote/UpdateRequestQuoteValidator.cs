namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateRequestQuote;

using FluentValidation;
using DConceptos_APK.Domain.Enums;
public class UpdateRequestQuoteValidator : AbstractValidator<UpdateRequestQuoteCommand>
{
    public UpdateRequestQuoteValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El Id de la solicitud de cotización es obligatorio.");
        
         RuleFor(x => x.Topic)
            .IsInEnum().WithMessage("El tema seleccionado no es válido")
            .When(x => x.Topic != null);

        RuleFor(x => x.Price).GreaterThan(0)
            .WithMessage("El precio debe ser mayor a 0.")
            .When(x => x.Price.HasValue);

        RuleFor(x => x.Place)
            .IsInEnum().WithMessage("El lugar seleccionado no es válido")
            .When(x => x.Place != null);

        RuleFor(x => x.Local)
            .IsInEnum().WithMessage("El local seleccionado no es válido")
            .When(x => x.Local != null);
        
        RuleFor(x => x.Space)
            .IsInEnum().WithMessage("El espacio seleccionado no es válido")
            .When(x => x.Space != null);

        RuleFor(x => x.Ubication)
            .IsInEnum().WithMessage("La ubicación seleccionada no es válida")
            .When(x => x.Ubication != null);
        
        RuleFor(x => x.ArchitecturalStyle)
            .IsInEnum().WithMessage("El estilo arquitectónico seleccionado no es válido")
            .When(x => x.ArchitecturalStyle != null);

        RuleFor(x => x.Specialities).NotEmpty()
            .WithMessage("Debe seleccionar al menos una especialidad.")
            .When(x => x.Specialities != null);

        RuleFor(x => x.Phases).NotEmpty()
            .WithMessage("Debe seleccionar al menos una fase del proyecto.")
            .When(x => x.Phases != null);
        
        RuleFor(x => x.ReferenceImage)
            .MaximumLength(500).WithMessage("La url de la imagen no se debe exceder de 500 caracteres")
            .When(x => !string.IsNullOrEmpty(x.ReferenceImage));

        RuleFor(x => x.Technician).NotNull()
            .WithMessage("Debe asignar un técnico.")
            .When(x => x.Technician != null);

        RuleFor(x => x.InspectedByTechnician).NotNull()
            .WithMessage("Debe indicar si el proyecto fue inspeccionado por el técnico.")
            .When(x => x.InspectedByTechnician != null);

        

        // Validar que Space corresponda al Topic
        RuleFor(x => x)
            .Must(x => RequestQuoteEnumExtensions.IsValidSpaceForTopic(x.Topic!.Value, x.Space!.Value))
            .WithMessage("El rango de espacio seleccionado no corresponde al tema del proyecto")
            .WithName("Space")
            .When(x => x.Topic.HasValue && x.Space.HasValue);

        // Validar que Local corresponda al Topic
        RuleFor(x => x)
            .Must(x => RequestQuoteEnumExtensions.IsValidLocalForTopic(x.Topic!.Value, x.Local!.Value))
            .WithMessage("El rango de locales seleccionado no corresponde al tema del proyecto")
            .WithName("Local")
            .When(x => x.Topic.HasValue && x.Local.HasValue);
    }
}
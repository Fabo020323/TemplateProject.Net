namespace DConceptos_APK.Application.Features.Projects.Commands.UpdateProject;
using FluentValidation;

public sealed class UpdateProjectValidator: AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("El ID del proyecto es obligatorio.");
        
        RuleFor(x => x.Name)
            .MinimumLength(3)
            .WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(100)
            .WithMessage("El nombre no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));
        
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción del proyecto no puede exceder los 500 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Description));
        
        RuleFor(x => x.CompleteUbication)
            .MaximumLength(200).WithMessage("La ubicación completa no puede exceder los 200 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.CompleteUbication));
        
        RuleFor(x => x.AreaMetersSquared)
            .GreaterThan(0).When(x => x.AreaMetersSquared.HasValue)
            .WithMessage("El área en metros cuadrados debe ser mayor que cero.")
            .When(x => x.AreaMetersSquared.HasValue);
    }
}
namespace DConceptos_APK.Application.Features.Projects.Commands.ArchiveProject;

using FluentValidation;

public sealed class ArchiveProjectValidator: AbstractValidator<ArchiveProjectCommand>
{
    public ArchiveProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("El ID del proyecto es obligatorio.");
        When(x => x.IsArchived == true, () =>
        {
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("La razón es obligatoria al archivar el proyecto.")
                .MinimumLength(10).WithMessage("La razón debe tener al menos 10 caracteres.")
                .MaximumLength(500).WithMessage("La razón no puede exceder los 500 caracteres.");
        });
        
        
    }
}
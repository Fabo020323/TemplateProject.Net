namespace DConceptos_APK.Application.Features.Projects.Commands.MarkAsCompletePhaseToProject;
using FluentValidation;

public sealed class MarkAsCompletePhaseToProjectValidator: AbstractValidator<MarkAsCompletePhaseToProjectCommand>
{
    public MarkAsCompletePhaseToProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("El ID del proyecto es obligatorio.");
        
        RuleFor(x => x.PhaseId)
            .NotEmpty().WithMessage("La fase del proyecto es obligatoria.");
    }
}
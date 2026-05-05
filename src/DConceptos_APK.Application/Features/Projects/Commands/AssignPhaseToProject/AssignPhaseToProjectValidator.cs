namespace DConceptos_APK.Application.Features.Projects.Commands.AssignPhaseToProject;
using FluentValidation;

public sealed class AssignPhaseToProjectValidator : AbstractValidator<AssignPhaseToProjectCommand>
{
    public AssignPhaseToProjectValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty().WithMessage("El ID del Proyecto no puede estar vacío.");
        RuleFor(x => x.Phase).IsInEnum().WithMessage("La Fase del Proyecto no es válida.");
    }
}
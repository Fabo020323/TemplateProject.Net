namespace DConceptos_APK.Application.Features.Projects.Commands.TogglePhaseVisibility;

using FluentValidation;

/// <summary>
/// Validador para TogglePhaseVisibilityCommand.
/// </summary>
public sealed class TogglePhaseVisibilityCommandValidator : AbstractValidator<TogglePhaseVisibilityCommand>
{
    public TogglePhaseVisibilityCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("El ID del proyecto es requerido");

        RuleFor(x => x.PhaseId)
            .NotEmpty()
            .WithMessage("El ID de la fase es requerido");

        // IsVisible es bool, no necesita validación adicional
    }
}

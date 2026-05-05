namespace DConceptos_APK.Application.Features.Projects.Commands.ChangeProjectState;

using DConceptos_APK.Domain.Enums;
using FluentValidation;

/// <summary>
/// Validador para ChangeProjectStateCommand.
/// </summary>
public sealed class ChangeProjectStateCommandValidator : AbstractValidator<ChangeProjectStateCommand>
{
    public ChangeProjectStateCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("El ID del proyecto es requerido");

        RuleFor(x => x.NewState)
            .IsInEnum()
            .WithMessage("El estado del proyecto debe ser un valor válido (Activo, Completado o Cancelado)");
    }
}

namespace DConceptos_APK.Application.Features.Projects.Commands.DeleteProject;

using FluentValidation;

/// <summary>
/// Validador para DeleteProjectCommand.
/// </summary>
public sealed class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("El ID del proyecto es requerido");
    }
}

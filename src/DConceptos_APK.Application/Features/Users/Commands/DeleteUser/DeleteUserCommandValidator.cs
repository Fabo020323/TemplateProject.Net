namespace DConceptos_APK.Application.Features.Users.Commands.DeleteUser;

using FluentValidation;

/// <summary>
/// Validador para DeleteUserCommand.
/// </summary>
public sealed class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("El ID del usuario es requerido")
            .WithErrorCode("USER_ID_REQUIRED");
    }
}

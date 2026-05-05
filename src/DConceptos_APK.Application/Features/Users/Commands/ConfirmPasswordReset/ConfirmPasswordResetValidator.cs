namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using FluentValidation;

/// <summary>
/// Validador para ConfirmPasswordResetCommand.
/// </summary>
/// <remarks>
/// Reglas de validación:
/// - Token: Requerido, formato GUID (36 caracteres)
/// - NewPassword:
///   * Mínimo 8 caracteres
///   * Al menos 1 mayúscula
///   * Al menos 1 minúscula
///   * Al menos 1 número
///   * Al menos 1 carácter especial
/// - ConfirmPassword: Debe coincidir con NewPassword
/// </remarks>
public sealed class ConfirmPasswordResetValidator
    : AbstractValidator<ConfirmPasswordResetCommand>
{
    public ConfirmPasswordResetValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("El token es requerido")
            .Length(36).WithMessage("El token no tiene un formato válido");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es requerida")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
            .Matches(@"[a-z]").WithMessage("La contraseña debe contener al menos una minúscula")
            .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número")
            .Matches(@"[\W_]").WithMessage("La contraseña debe contener al menos un carácter especial");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("La confirmación de contraseña es requerida")
            .Equal(x => x.NewPassword).WithMessage("Las contraseñas no coinciden");
    }
}
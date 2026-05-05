using FluentValidation;

namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

public sealed class ChangePasswordValidator: AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido.")
            .EmailAddress().WithMessage("El email no es válido.");
        
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("La contraseña actual es requerida.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es requerida.")
            .MinimumLength(6).WithMessage("La nueva contraseña debe tener al menos 6 caracteres.");
        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty().WithMessage("La confirmación de la nueva contraseña es requerida.")
            .Equal(x => x.NewPassword).WithMessage("La confirmación de la nueva contraseña no coincide.");
    }
}
using DConceptos_APK.Domain.Enums;
using FluentValidation;

namespace DConceptos_APK.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.CompleteName)
        .NotEmpty().WithMessage("El nombre completo es requerido.")
        .MinimumLength(3).WithMessage("El nombre completo debe tener al menos 3 caracteres.")
        .MaximumLength(50).WithMessage("El nombre completo no debe exceder los 50 caracteres.");

        RuleFor(x => x.Email)
        .NotEmpty().WithMessage("El correo electrónico es requerido.")
        .MaximumLength(254).WithMessage("El correo electrónico no debe exceder los 50 caracteres.")
        .EmailAddress().WithMessage("El correo electrónico no es válido.");

        RuleFor(x => x.Password)
        .NotEmpty().WithMessage("La contraseña es requerida.")
        .MaximumLength(50).WithMessage("La contraseña puede tener como máximo 50 caracteres")
        .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

        RuleFor(x => x.Rol)
        .IsInEnum().WithMessage("El rol de usuario no es válido.")
        .NotEqual(RolUser.SuperAdmin).WithMessage("No se puede crear un SuperAdmin");

        RuleFor(x => x.Telefono)
        .MaximumLength(20).WithMessage("El número de teléfono no debe exceder los 20 caracteres.")
        .When(x => !string.IsNullOrEmpty(x.Telefono));

    }
}
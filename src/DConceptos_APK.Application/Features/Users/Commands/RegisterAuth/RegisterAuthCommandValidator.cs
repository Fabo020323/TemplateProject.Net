namespace DConceptos_APK.Application.Features.Users.Commands.RegisterAuth;

using FluentValidation;
using DConceptos_APK.Domain.Enums;

public sealed class RegisterAuthCommandValidator : AbstractValidator<RegisterAuthCommand>
{
    public RegisterAuthCommandValidator()
    {
        RuleFor(x => x.CompleteName)
            .NotEmpty().WithMessage("El nombre completo es requerido.")
            .MaximumLength(200).WithMessage("El nombre completo no puede exceder los 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es requerido.")
            .EmailAddress().WithMessage("El correo electrónico no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

         RuleFor(x => x.Role)
            .Equal(RolUser.Cliente)
            .WithMessage("Solo se puede registrar como Cliente");

        RuleFor(x => x.Telefono)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.AvatarUrl)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.AvatarUrl));
    }
}
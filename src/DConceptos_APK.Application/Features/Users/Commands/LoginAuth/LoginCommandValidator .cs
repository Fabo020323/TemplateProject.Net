namespace DConceptos_APK.Application.Features.Users.Commands.Login;

using FluentValidation;

public sealed class LoginCommandValidator: AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).
        NotEmpty().WithMessage("El email no puede estar vacío")
        .EmailAddress().WithMessage("El formato del email es incorrecto");

        RuleFor(x => x.Password)
        .NotEmpty().WithMessage("La contraseña no puede estar vacía")
        .MaximumLength(50).MinimumLength(4);
    }
}
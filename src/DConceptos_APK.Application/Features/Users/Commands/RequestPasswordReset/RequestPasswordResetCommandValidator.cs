namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;
using FluentValidation;

public sealed class RequestPasswordResetCommandValidator: AbstractValidator<RequestPasswordResetCommand>
{
    public RequestPasswordResetCommandValidator()
    {
        RuleFor(x => x.email)
        .NotEmpty().WithMessage("El correo electrónico es requerido")
        .EmailAddress().WithMessage("El correo electrónico no es válido");
    }
}
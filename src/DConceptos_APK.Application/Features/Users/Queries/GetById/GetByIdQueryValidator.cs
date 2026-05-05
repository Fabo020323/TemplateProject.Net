namespace DConceptos_APK.Application.Features.Users.Queries.GetById;

using FluentValidation;

/// <summary>
/// Validador para GetByIdQuery.
/// Valida que el UserId sea un Guid válido (no vacío).
/// Se ejecuta automáticamente por ValidationBehavior antes del Handler.
/// </summary>
public sealed class GetByIdQueryValidator : AbstractValidator<GetByIdQuery>
{
    public GetByIdQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("El ID del usuario es requerido")
            .WithErrorCode("INVALID_USER_ID")
            .NotEqual(Guid.Empty)
            .WithMessage("El ID del usuario no puede ser vacío")
            .WithErrorCode("INVALID_USER_ID");
    }
}

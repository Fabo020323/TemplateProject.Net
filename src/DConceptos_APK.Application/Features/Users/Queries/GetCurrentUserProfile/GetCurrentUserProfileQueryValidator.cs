namespace DConceptos_APK.Application.Features.Users.Queries.GetCurrentUserProfile;

using FluentValidation;

/// <summary>
/// Validador para GetCurrentUserProfileQuery.
/// Valida que el UserId sea un Guid válido (no vacío).
/// </summary>
public sealed class GetCurrentUserProfileQueryValidator : AbstractValidator<GetCurrentUserProfileQuery>
{
    public GetCurrentUserProfileQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("El ID del usuario no puede estar vacío.")
            .WithErrorCode("INVALID_USER_ID");
    }
}

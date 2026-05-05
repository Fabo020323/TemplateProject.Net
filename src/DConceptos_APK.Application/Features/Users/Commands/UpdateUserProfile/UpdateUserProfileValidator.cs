using FluentValidation;

namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUserProfile;

/// <summary>
/// Validador para UpdateUserProfileCommand.
/// Valida que al menos un campo sea proporcionado para actualizar.
/// </summary>
public class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileValidator()
    {
        // Validar que al menos un campo sea proporcionado
        RuleFor(x => x)
            .Must(command => 
                !string.IsNullOrWhiteSpace(command.NombreCompleto) ||
                command.Telefono != null ||
                command.AvatarStream != null)
            .WithMessage("Debe proporcionar al menos un campo para actualizar (NombreCompleto, Telefono o Avatar)");

        // Validar nombre completo si se proporciona
        When(x => !string.IsNullOrWhiteSpace(x.NombreCompleto), () =>
        {
            RuleFor(x => x.NombreCompleto)
                .MinimumLength(3)
                .WithMessage("El nombre completo debe tener al menos 3 caracteres")
                .MaximumLength(100)
                .WithMessage("El nombre completo no puede exceder 100 caracteres")
                .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$")
                .WithMessage("El nombre completo solo puede contener letras y espacios");
        });

        // Validar teléfono si se proporciona (y no está vacío)
        When(x => !string.IsNullOrWhiteSpace(x.Telefono), () =>
        {
            RuleFor(x => x.Telefono)
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("El formato del teléfono no es válido. Use formato internacional (ej: +573001234567)");
        });

        // Validar avatar si se proporciona
        When(x => x.AvatarStream != null, () =>
        {
            RuleFor(x => x.AvatarFileName)
                .NotEmpty()
                .WithMessage("El nombre del archivo de avatar es requerido cuando se proporciona un avatar");

            RuleFor(x => x.AvatarContentType)
                .NotEmpty()
                .WithMessage("El tipo de contenido del avatar es requerido")
                .Must(BeAValidImageType)
                .WithMessage("El avatar debe ser una imagen válida (jpeg, png, webp, gif)");

            RuleFor(x => x.AvatarStream!.Length)
                .LessThanOrEqualTo(10 * 1024 * 1024) // 10MB
                .WithMessage("El avatar no puede exceder 10MB");
        });
    }

    private bool BeAValidImageType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
        return allowedTypes.Contains(contentType.ToLowerInvariant());
    }
}

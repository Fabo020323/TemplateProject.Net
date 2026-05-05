namespace DConceptos_APK.Application.DTOs;

/// <summary>
/// DTO para la actualización de perfil de usuario.
/// </summary>
public record UpdateUserProfileDto
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime UpdatedAt { get; init; }
}

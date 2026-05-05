namespace DConceptos_APK.WebApi.Contracts.Users;

/// <summary>
/// Request para actualizar el perfil de un usuario.
/// </summary>
public record UpdateUserProfileRequest(
    string? NombreCompleto,
    string? Telefono,
    IFormFile? Avatar
);

namespace DConceptos_APK.WebApi.Contracts.Users;

using DConceptos_APK.Domain.Enums;

public record CreateUserRequest(
    string NombreCompleto,
    string Email,
    string Password,
    RolUser Rol,
    string? Telefono = null,
    string? AvatarUrl = null
);

namespace DConceptos_APK.WebApi.Contracts.Auth;
using DConceptos_APK.Domain.Enums;
public record RegisterRequest(
    string NombreCompleto,
    string Email,
    string Password,
    RolUser Rol = RolUser.Cliente,
    string? Telefono = null,
    string? AvatarUrl = null
);
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUserProfile;

/// <summary>
/// Comando para actualizar el perfil de un usuario.
/// </summary>
/// <param name="UserId">ID del usuario a actualizar</param>
/// <param name="NombreCompleto">Nuevo nombre completo (opcional)</param>
/// <param name="Telefono">Nuevo teléfono (opcional)</param>
/// <param name="AvatarStream">Stream del avatar a subir (opcional)</param>
/// <param name="AvatarFileName">Nombre del archivo de avatar (opcional)</param>
/// <param name="AvatarContentType">Tipo de contenido del avatar (opcional)</param>
public record UpdateUserProfileCommand(
    Guid UserId,
    string? NombreCompleto,
    string? Telefono,
    Stream? AvatarStream,
    string? AvatarFileName,
    string? AvatarContentType
) : IRequest<Result<UpdateUserProfileDto>>;

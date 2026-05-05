namespace DConceptos_APK.Application.Features.Users.Commands.DeleteUser;

/// <summary>
/// Respuesta del comando DeleteUser.
/// </summary>
public sealed record DeleteUserResponse(
    Guid UserId,
    string Email,
    string Message
);

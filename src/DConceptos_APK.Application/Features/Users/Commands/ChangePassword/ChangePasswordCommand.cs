namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

using MediatR;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;

/// <summary>
/// Command para cambiar la contraseña de un usuario autenticado.
/// </summary>
public sealed record ChangePasswordCommand(
    string Email, 
    string CurrentPassword, 
    string NewPassword, 
    string ConfirmNewPassword) 
    : IRequest<Result<PasswordOperationResponseDto>>;
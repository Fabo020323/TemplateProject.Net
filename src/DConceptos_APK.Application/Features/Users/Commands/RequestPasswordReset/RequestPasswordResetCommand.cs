namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Command para solicitar el reseteo de contraseña.
/// </summary>
public sealed record RequestPasswordResetCommand(string email) 
    : IRequest<Result<PasswordOperationResponseDto>>;
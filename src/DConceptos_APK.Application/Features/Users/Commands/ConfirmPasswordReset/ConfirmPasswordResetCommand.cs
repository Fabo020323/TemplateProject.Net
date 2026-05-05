namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para confirmar reseteo de contraseña con token.
/// </summary>
public record ConfirmPasswordResetCommand(
    string Token,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result<string>>;
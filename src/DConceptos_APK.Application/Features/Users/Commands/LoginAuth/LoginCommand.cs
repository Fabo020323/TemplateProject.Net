using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

namespace DConceptos_APK.Application.Features.Users.Commands.Login;

/// <summary>
/// Command para autenticar un usuario y generar token JWT.
/// </summary>
public sealed record LoginCommand(
    string Email, 
    string Password) : IRequest<Result<LoginResponseDto>>;

namespace DConceptos_APK.Application.Features.Users.Commands.RegisterAuth;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Command para registrar un nuevo usuario (auto-registro público).
/// </summary>
public sealed record RegisterAuthCommand(
    string CompleteName,
    string Email,
    string Password,
    RolUser Role = RolUser.Cliente,
    string? Telefono = null,
    string? AvatarUrl = null
) : IRequest<Result<RegisterResponseDto>>;
namespace DConceptos_APK.Application.DTOs;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// DTO de respuesta para login exitoso.
/// </summary>
public sealed record LoginResponseDto(
    string Token,
    Guid UserId,
    string Email,
    string CompleteName,
    RolUser Role,
    DateTime ExpiresAt,
    string? Phone,
    string? AvatarUrl
    );

public sealed record class RegisterResponseDto(
    Guid UserId,
    string Token,
    string Email,
    string CompleteName,
    RolUser Role,
    DateTime CreatedAt,
    DateTime ExpiresAt);

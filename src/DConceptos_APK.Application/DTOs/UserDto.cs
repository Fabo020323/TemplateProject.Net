namespace DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
// DTO 1: Para listar (menos datos)
public sealed record UserListDto  // ← Para GET /api/users (lista)
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    // Solo datos esenciales para mostrar en lista
}

// DTO 2: Para detalle (más datos)
public sealed record UserDetailDto  // ← Para GET /api/users/{id} (detalle)
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime FechaCreacion { get; init; }
    public DateTime? FechaUltimoAcceso { get; init; }
    // Información completa del usuario
}

// DTO 3: Para crear (datos de entrada)
public sealed record CreateUserDto  // ← Para POST /api/users (crear)
{
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public string? Telefono { get; init; }
    // Solo datos necesarios para crear
}

// DTO 4: Para actualizar (datos de entrada)
public sealed record UpdateUserDto  // ← Para PUT /api/users/{id} (actualizar)
{
    public string NombreCompleto { get; init; } = string.Empty;
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
}

// NOTA: Para operaciones de contraseña usamos PasswordOperationResponseDto 
// definido en ForgotPasswordRequestDto.cs
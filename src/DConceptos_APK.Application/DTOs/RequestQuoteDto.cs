namespace DConceptos_APK.Application.DTOs;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// DTO para crear una nueva solicitud de cotización.
/// </summary>
public sealed record CreateRequestQuoteDto
{
    /// <summary>
    /// ID del usuario cliente que solicita la cotización.
    /// </summary>
    public Guid UserId { get; init; }
    
    /// <summary>
    /// Tema del proyecto (Arquitectura, Ingeniería, etc.).
    /// </summary>
    public Topic Topic { get; init; }
    
    /// <summary>
    /// Lugar del proyecto.
    /// </summary>
    public Places Place { get; init; }
    
    /// <summary>
    /// Rango de locales.
    /// </summary>
    public Locals Local { get; init; }
    
    /// <summary>
    /// Espacio específico del proyecto.
    /// </summary>
    public Space Space { get; init; }
    
    /// <summary>
    /// Ubicación geográfica.
    /// </summary>
    public Ubication Ubication { get; init; }
    
    /// <summary>
    /// Estilo arquitectónico.
    /// </summary>
    public ArchitecturalStyle ArchitecturalStyle { get; init; }
    
    /// <summary>
    /// Lista de especialidades contratadas.
    /// </summary>
    public List<SpecialityToBeHired> Specialities { get; init; } = new();
    
    /// <summary>
    /// Fases del proyecto.
    /// </summary>
    public List<ProjectPhase> Phases { get; init; } = new();
    
    /// <summary>
    /// URL de la imagen de referencia (opcional).
    /// </summary>
    public string? ReferenceImage { get; init; }
}

/// <summary>
/// DTO para asignar un técnico a una solicitud de cotización.
/// </summary>
public sealed record AssignTechnicianToRequestQuoteDto 
{
    /// <summary>
    /// Email del técnico a asignar.
    /// </summary>
    public string Email { get; init; } = string.Empty;
    
    /// <summary>
    /// Número de referencia de la solicitud.
    /// </summary>
    public string ReferenceNumber { get; init; } = string.Empty;
    
    /// <summary>
    /// Mensaje opcional para el técnico.
    /// </summary>
    public string? Message { get; init; }
}

/// <summary>
/// DTO para representar una solicitud de cotización completa.
/// Se usa para retornar datos en consultas (Queries).
/// </summary>
public sealed record RequestQuoteDto
{
    /// <summary>
    /// ID único de la solicitud.
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// Número de referencia único (formato: DC-YYYY-XXXXXXXX).
    /// </summary>
    public string ReferenceNumber { get; init; } = string.Empty;
    
    /// <summary>
    /// Tema del proyecto (Arquitectura, Ingeniería, etc.).
    /// </summary>
    public Topic Topic { get; init; }
    
    /// <summary>
    /// Lugar del proyecto.
    /// </summary>
    public Places Place { get; init; }
    
    /// <summary>
    /// Rango de locales.
    /// </summary>
    public Locals Local { get; init; }
    
    /// <summary>
    /// Espacio específico del proyecto.
    /// </summary>
    public Space Space { get; init; }
    
    /// <summary>
    /// Ubicación geográfica.
    /// </summary>
    public Ubication Ubication { get; init; }
    
    /// <summary>
    /// Estilo arquitectónico.
    /// </summary>
    public ArchitecturalStyle ArchitecturalStyle { get; init; }
    
    /// <summary>
    /// Lista de especialidades contratadas.
    /// </summary>
    public List<SpecialityToBeHired> Specialities { get; init; } = new();
    
    /// <summary>
    /// Fases del proyecto.
    /// </summary>
    public List<ProjectPhase> Phases { get; init; } = new();
    
    /// <summary>
    /// URL de la imagen de referencia (opcional).
    /// </summary>
    public string? ReferenceImage { get; init; }
    
    /// <summary>
    /// Precio calculado de la solicitud.
    /// </summary>
    public double Price { get; init; }
    
    /// <summary>
    /// Estado actual de la solicitud.
    /// </summary>
    public RequestState RequestState { get; init; }
    
    /// <summary>
    /// Información del cliente.
    /// </summary>
    public ClientInfoDto Cliente { get; init; } = null!;
    
    /// <summary>
    /// Información del técnico asignado (puede ser null).
    /// </summary>
    public TechnicalInfoDto? Technical { get; init; }
    
    /// <summary>
    /// Razón del rechazo (solo si está rechazada).
    /// </summary>
    public string? RejectionReason { get; init; }
    
    /// <summary>
    /// Fecha de rechazo.
    /// </summary>
    public DateTime? RejectedAt { get; init; }
    
    /// <summary>
    /// Fecha de aprobación.
    /// </summary>
    public DateTime? ApprovedAt { get; init; }
    
    /// <summary>
    /// Fecha de creación.
    /// </summary>
    public DateTime CreatedAt { get; init; }
    
    /// <summary>
    /// Fecha de última actualización.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// DTO con información básica del cliente.
/// </summary>
public sealed record ClientInfoDto
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Telefono { get; init; }
}

/// <summary>
/// DTO con información básica del técnico.
/// </summary>
public sealed record TechnicalInfoDto
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Telefono { get; init; }
}

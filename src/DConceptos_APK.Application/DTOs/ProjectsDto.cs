namespace DConceptos_APK.Application.DTOs;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// DTO de respuesta con información completa del proyecto.
/// Se usa en operaciones que retornan un proyecto (crear, actualizar, asignar fases).
/// </summary>
public sealed record ProjectDto
{
    public Guid Id { get; init; }
    public string ReferenceIdProject { get; init; } = string.Empty;
    public string? Name { get; init; }
    public string? Description { get; init; }
    
    // Ubicación
    public string? CompleteUbication { get; init; }
    public double AreaMetersSquared { get; init; }
    
    // Relaciones (FK en vez de navegación)
    public Guid RequestQuoteId { get; init; }
    
    // Estado y fechas
    public EstadoProyecto Estado { get; init; }
    public DateTime? EstimatedEndDate { get; init; }
    public DateTime? ActualEndDate { get; init; }
    
    // Archivado
    public bool IsArchived { get; init; }
    public DateTime? ArchivedAt { get; init; }
    public string? ArchiveReason { get; init; }
    
    // Fases del proyecto
    public List<PhaseProjectDto> Phases { get; init; } = [];
    
    // Fechas de auditoría
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// DTO de respuesta para una fase del proyecto.
/// </summary>
public sealed record PhaseProjectDto
{
    public Guid Id { get; init; }
    public Guid ProjectId { get; init; }
    public ProjectPhase ProjectPhase { get; init; }
    public string? Description { get; init; }
    public EstadoFase PhaseState { get; init; }
    public bool IsVisibleToClient { get; init; }
    public DateTime? AproximateStartDate { get; init; }
    public DateTime? StartDate {get; init;}
    public DateTime? AproximateEndDate { get; init; }
    public DateTime? EndDate {get;init;}
    public string? ExplicationUrl { get; init; }
    
    /// <summary>
    /// Subfases de esta fase (máximo 2 niveles).
    /// </summary>
    public List<PhaseProjectDto> SubPhases { get; init; } = [];
}

public sealed record TimeLinePhasesProjectDto
{
    public string NamePhaseEntity { get; init; } = string.Empty;
    public DateTime? CreateOrStartAt { get; init; }
    public DateTime? EndDate { get; init; }
}
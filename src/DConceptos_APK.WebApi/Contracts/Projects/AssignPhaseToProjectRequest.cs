namespace DConceptos_APK.WebApi.Contracts.Projects;

using System.ComponentModel.DataAnnotations;
using DConceptos_APK.Domain.Enums;

/// <summary>
/// Request para asignar una fase a un proyecto.
/// </summary>
public sealed record AssignPhaseToProjectRequest
{
    /// <summary>
    /// Fase del proyecto a asignar.
    /// </summary>
    /// <example>DesignProject</example>
    [Required(ErrorMessage = "La fase del proyecto es requerida")]
    public ProjectPhase Phase { get; init; }
}

namespace DConceptos_APK.WebApi.Contracts.Projects;

using DConceptos_APK.Domain.Enums;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request para cambiar el estado de un proyecto.
/// </summary>
public sealed record ChangeProjectStateRequest
{
    /// <summary>
    /// Nuevo estado del proyecto.
    /// </summary>
    /// <remarks>
    /// Valores permitidos:
    /// - 1 = Activo
    /// - 2 = Completado
    /// - 3 = Cancelado (eliminará el proyecto del sistema)
    /// </remarks>
    /// <example>2</example>
    [Required(ErrorMessage = "El nuevo estado es requerido")]
    public EstadoProyecto NewState { get; init; }
}

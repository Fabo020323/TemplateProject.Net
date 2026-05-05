namespace DConceptos_APK.WebApi.Contracts.Projects;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request para cambiar la visibilidad de una fase para el cliente.
/// </summary>
public sealed record TogglePhaseVisibilityRequest
{
    /// <summary>
    /// Indica si la fase debe ser visible para el cliente.
    /// </summary>
    /// <remarks>
    /// - true: La fase será visible para el cliente
    /// - false: La fase estará oculta para el cliente
    /// </remarks>
    /// <example>true</example>
    [Required(ErrorMessage = "El estado de visibilidad es requerido")]
    public required bool IsVisible { get; init; }
}

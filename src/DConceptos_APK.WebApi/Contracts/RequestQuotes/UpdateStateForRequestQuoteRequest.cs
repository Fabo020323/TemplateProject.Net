namespace DConceptos_APK.WebApi.Contracts.RequestQuotes;

using DConceptos_APK.Domain.Enums;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request para actualizar el estado de una solicitud de cotización.
/// </summary>
/// <remarks>
/// Estados válidos:
/// - Pendiente (no se puede cambiar manualmente a este estado)
/// - EnRevision
/// - Aprobada
/// - Rechazada (requiere razón)
/// </remarks>
public sealed record UpdateStateForRequestQuoteRequest
{
    /// <summary>
    /// Nuevo estado de la solicitud.
    /// </summary>
    /// <example>Aprobada</example>
    [Required(ErrorMessage = "El estado es requerido")]
    public RequestState RequestState { get; init; }
    
    /// <summary>
    /// Razón del rechazo (requerido solo cuando el estado es Rechazada).
    /// </summary>
    /// <example>El proyecto no cumple con los requisitos mínimos</example>
    public string? Reason { get; init; }
}

namespace DConceptos_APK.WebApi.Contracts.RequestQuotes;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request para asignar un técnico a una solicitud de cotización.
/// </summary>
public sealed record AssignTechnicianToRequestQuoteRequest
{
    /// <summary>
    /// Email del técnico a asignar.
    /// </summary>
    /// <example>tecnico@dconceptos.com</example>
    [Required(ErrorMessage = "El email del técnico es requerido")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido")]
    public string Email { get; init; } = string.Empty;
}

namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad RequestQuote (Solicitud de Cotización).
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class RequestQuoteErrors
{
    public static Error NotFound(Guid requestQuoteId) => 
        Error.NotFound(
            "REQUEST_QUOTE_NOT_FOUND", 
            $"Solicitud de cotización con ID {requestQuoteId} no encontrada");

    public static Error InvalidId() => 
        Error.Validation(
            "INVALID_REQUEST_QUOTE_ID", 
            "El ID de la solicitud de cotización no es válido");

    public static Error InvalidStatus() => 
        Error.BusinessRule(
            "INVALID_REQUEST_QUOTE_STATUS", 
            "El estado de la solicitud de cotización no permite esta operación");

    public static Error NotOwner(Guid userId) => 
        Error.Forbidden(
            "REQUEST_QUOTE_NOT_OWNER", 
            "No tienes permisos para acceder a esta solicitud de cotización");

    public static Error AlreadyProcessed() => 
        Error.BusinessRule(
            "REQUEST_QUOTE_ALREADY_PROCESSED", 
            "Esta solicitud de cotización ya ha sido procesada");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "REQUEST_QUOTE_DATABASE_ERROR", 
            "Error al acceder a la base de datos de solicitudes de cotización");

    public static Error UnexpectedError() => 
        Error.Unexpected(
            "REQUEST_QUOTE_UNEXPECTED_ERROR", 
            "Ocurrió un error inesperado al procesar la solicitud");
}

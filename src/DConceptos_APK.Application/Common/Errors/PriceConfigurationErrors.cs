namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad PriceConfiguration (Configuración de Precios).
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class PriceConfigurationErrors
{
    public static Error NotFound(Guid priceConfigId) => 
        Error.NotFound(
            "PRICE_CONFIG_NOT_FOUND", 
            $"Configuración de precio con ID {priceConfigId} no encontrada");

    public static Error NotFoundByServiceType(string serviceType) => 
        Error.NotFound(
            "PRICE_CONFIG_SERVICE_NOT_FOUND", 
            $"No se encontró configuración de precio para el tipo de servicio: {serviceType}");

    public static Error InvalidId() => 
        Error.Validation(
            "INVALID_PRICE_CONFIG_ID", 
            "El ID de la configuración de precio no es válido");

    public static Error InvalidPriceRange() => 
        Error.Validation(
            "INVALID_PRICE_RANGE", 
            "El rango de precios no es válido (mínimo debe ser menor que máximo)");

    public static Error DuplicateServiceType(string serviceType) => 
        Error.Conflict(
            "PRICE_CONFIG_DUPLICATE_SERVICE", 
            $"Ya existe una configuración de precio para el tipo de servicio: {serviceType}");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "PRICE_CONFIG_DATABASE_ERROR", 
            "Error al acceder a la base de datos de configuraciones de precio");

    public static Error UnexpectedError() => 
        Error.Unexpected(
            "PRICE_CONFIG_UNEXPECTED_ERROR", 
            "Ocurrió un error inesperado al procesar la solicitud");
}

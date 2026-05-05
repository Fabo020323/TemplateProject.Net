namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Métodos de pago disponibles en DConceptos.
/// </summary>
/// <remarks>
/// Integración con Stripe:
/// - TarjetaCredito: Stripe Card Payments
/// - TarjetaDebito: Stripe Card Payments
/// - Transferencia: Stripe ACH o manual verification
/// - Efectivo: Registro manual en sistema
/// </remarks>
public enum MetodoPago
{
    /// <summary>
    /// Pago con tarjeta de crédito (Stripe).
    /// </summary>
    TarjetaCredito = 1,

    /// <summary>
    /// Pago con tarjeta de débito (Stripe).
    /// </summary>
    TarjetaDebito = 2,

    /// <summary>
    /// Transferencia bancaria.
    /// </summary>
    Transferencia = 3,

    /// <summary>
    /// Pago en efectivo (registro manual).
    /// </summary>
    Efectivo = 4
}

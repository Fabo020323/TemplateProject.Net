namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Tipos de notificaciones que se envían a los usuarios.
/// </summary>
/// <remarks>
/// Cada tipo puede manejarse de forma diferente en la UI:
/// - Informativa: Badge azul
/// - Advertencia: Badge amarillo
/// - Urgente: Badge rojo, sonido adicional
/// - Sistema: Badge gris
/// </remarks>
public enum TipoNotificacion
{
    /// <summary>
    /// Notificación informativa general.
    /// </summary>
    Informativa = 1,

    /// <summary>
    /// Advertencia que requiere atención.
    /// </summary>
    Advertencia = 2,

    /// <summary>
    /// Notificación urgente (ej: pago rechazado, plazo vencido).
    /// </summary>
    Urgente = 3,

    /// <summary>
    /// Mensaje del sistema (ej: mantenimiento programado).
    /// </summary>
    Sistema = 4
}

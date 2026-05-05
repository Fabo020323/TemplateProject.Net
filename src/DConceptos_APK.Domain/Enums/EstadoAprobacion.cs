namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Estados de aprobación aplicables a Entregables y otros elementos.
/// </summary>
/// <remarks>
/// Flujo típico:
/// PendienteRevision → Aprobado
///                  ↘ Rechazado → PendienteRevision (con correcciones)
///
/// - PendienteRevision: Entregable enviado, esperando feedback del cliente
/// - Aprobado: Cliente aceptó el entregable
/// - Rechazado: Cliente solicitó cambios o correcciones
/// </remarks>
public enum EstadoAprobacion
{
    /// <summary>
    /// Pendiente de revisión por el cliente.
    /// </summary>
    PendienteRevision = 1,

    /// <summary>
    /// Aprobado por el cliente.
    /// </summary>
    Aprobado = 2,

    /// <summary>
    /// Rechazado - requiere correcciones.
    /// </summary>
    Rechazado = 3
}

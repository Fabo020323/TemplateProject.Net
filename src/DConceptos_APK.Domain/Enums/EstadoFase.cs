namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Estados de una Fase dentro de un Proyecto.
/// </summary>
/// <remarks>
/// Flujo típico:
/// Pendiente → EnProceso → Completada
///
/// - Pendiente: Fase que aún no ha iniciado (bloqueada por otra fase)
/// - EnProceso: Fase actualmente en ejecución
/// - Completada: Todos los entregables de la fase aprobados
/// </remarks>
public enum EstadoFase
{
    /// <summary>
    /// Fase pendiente de iniciar.
    /// </summary>
    Pendiente = 1,

    /// <summary>
    /// Fase en proceso de ejecución.
    /// </summary>
    EnProceso = 2,

    /// <summary>
    /// Fase completada exitosamente.
    /// </summary>
    Completada = 3
}

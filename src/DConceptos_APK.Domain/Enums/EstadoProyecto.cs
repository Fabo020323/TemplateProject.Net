namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Estados del ciclo de vida de un Proyecto de diseño interior/arquitectónico.
/// </summary>
/// <remarks>
/// Flujo típico:
/// Activo → Completado
///       ↘ Cancelado
///
/// - Activo: Proyecto en ejecución, con fases y entregables pendientes
/// - Completado: Todas las fases y entregables aprobados
/// - Cancelado: Proyecto detenido por cliente o problemas
/// </remarks>
public enum EstadoProyecto
{
    /// <summary>
    /// Proyecto en ejecución activa.
    /// </summary>
    Activo = 1,

    /// <summary>
    /// Proyecto completado exitosamente.
    /// </summary>
    Completado = 2,

    /// <summary>
    /// Proyecto cancelado antes de completarse.
    /// </summary>
    Cancelado = 3
}

namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Estados del ciclo de vida de una Obra de construcción.
/// </summary>
/// <remarks>
/// Flujo típico:
/// Planificada → EnEjecucion → Finalizada
///            ↘ Pausada → EnEjecucion
///
/// - Planificada: Obra programada pero no iniciada
/// - EnEjecucion: Obra en construcción activa
/// - Pausada: Temporalmente detenida (clima, materiales, etc.)
/// - Finalizada: Obra completada y entregada
/// </remarks>
public enum EstadoObra
{
    /// <summary>
    /// Obra planificada pero no iniciada.
    /// </summary>
    Planificada = 1,

    /// <summary>
    /// Obra en ejecución activa.
    /// </summary>
    EnEjecucion = 2,

    /// <summary>
    /// Obra temporalmente pausada.
    /// </summary>
    Pausada = 3,

    /// <summary>
    /// Obra finalizada y entregada.
    /// </summary>
    Finalizada = 4
}

namespace DConceptos_APK.Application.Common.Interfaces;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// Servicio para cálculo de precios de solicitudes de cotización.
/// </summary>
public interface IPricingService
{
    /// <summary>
    /// Calcula el precio aproximado de una solicitud de cotización basado en:
    /// PRECIO FINAL = (Promedio de Espacios × Especialidades × Fases × Estilo) + Ubicación
    /// </summary>
    /// <param name="topic">Tema del proyecto</param>
    /// <param name="space">Rango de espacio</param>
    /// <param name="specialities">Lista de especialidades a contratar</param>
    /// <param name="phases">Lista de fases del proyecto</param>
    /// <param name="style">Estilo arquitectónico</param>
    /// <param name="ubication">Ubicación del proyecto</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Precio calculado</returns>
    Task<double> CalculatePriceAsync(
        Topic topic,
        Space space,
        IEnumerable<SpecialityToBeHired> specialities,
        IEnumerable<ProjectPhase> phases,
        ArchitecturalStyle style,
        Ubication ubication,
        CancellationToken cancellationToken = default);
}

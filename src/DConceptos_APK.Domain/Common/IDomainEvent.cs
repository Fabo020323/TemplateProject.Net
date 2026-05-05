namespace DConceptos_APK.Domain.Common;

/// <summary>
/// Interfaz base para todos los eventos de dominio.
/// NO depende de frameworks externos (MediatR) para mantener Domain puro.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Fecha y hora en que ocurrió el evento (UTC).
    /// </summary>
    DateTime OccurredOn { get; }
}

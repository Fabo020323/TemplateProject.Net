using DConceptos_APK.Application.Common.Interfaces;

namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio que encapsula DateTime.UtcNow para hacerlo mockeable en tests.
/// </summary>
public class DateTimeService : IDateTime
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime Now => DateTime.Now;

}
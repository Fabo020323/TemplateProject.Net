namespace DConceptos_APK.Domain.ValueObjects;

using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;
/// <summary>
/// Value Object que representa un rango de fechas con validaciones.
/// </summary>
/// <remarks>
/// ¿Para qué sirve DateRange?
/// - Garantiza que FechaFin >= FechaInicio
/// - Previene rangos inválidos en el dominio
/// - Facilita cálculos de duración y validaciones
///
/// En DConceptos, DateRange se usa en:
/// - Fases del proyecto (fechas inicio/fin de cada fase)
/// - Duración estimada de actividades en obras
/// - Períodos de facturación o reportes
/// </remarks>
public sealed class DateRange : ValueObject
{
    /// <summary>
    /// Fecha de inicio del rango (inclusive).
    /// </summary>
    public DateTime FechaInicio { get; }

    /// <summary>
    /// Fecha de fin del rango (inclusive).
    /// </summary>
    public DateTime FechaFin { get; }

    /// <summary>
    /// Constructor privado. Usar DateRange.Create() para instanciar.
    /// </summary>
    private DateRange(DateTime fechaInicio, DateTime fechaFin)
    {
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    /// <summary>
    /// Crea un DateRange validando que FechaFin >= FechaInicio.
    /// </summary>
    public static DateRange Create(DateTime fechaInicio, DateTime fechaFin)
    {
        // Validar que FechaFin no sea anterior a FechaInicio
        if (fechaFin < fechaInicio)
            throw new InvalidValueException("INVALID_RANGE", "La fecha de fin no puede ser anterior a la fecha de inicio");

        // Normalizar a medianoche (ignorar horas)
        var inicio = fechaInicio.Date;
        var fin = fechaFin.Date;

        return new DateRange(inicio, fin);
    }

    /// <summary>
    /// Crea un rango desde una fecha de inicio con una duración en días.
    /// </summary>
    public static DateRange CreateWithDuration(DateTime fechaInicio, int dias)
    {
        if (dias < 0)
            throw new InvalidValueException("INVALID_DURATION", "La duración en días no puede ser negativa");

        var fechaFin = fechaInicio.AddDays(dias);
        return Create(fechaInicio, fechaFin);
    }

    /// <summary>
    /// Calcula la duración total en días (inclusive).
    /// </summary>
    public int GetDurationInDays()
    {
        return (FechaFin - FechaInicio).Days + 1; // +1 porque ambos extremos son inclusivos
    }

    /// <summary>
    /// Calcula la duración en días hábiles (asumiendo lunes a viernes).
    /// </summary>
    public int GetWorkingDays()
    {
        int diasHabiles = 0;
        var fecha = FechaInicio;

        while (fecha <= FechaFin)
        {
            if (fecha.DayOfWeek != DayOfWeek.Saturday &&
                fecha.DayOfWeek != DayOfWeek.Sunday)
            {
                diasHabiles++;
            }
            fecha = fecha.AddDays(1);
        }

        return diasHabiles;
    }

    /// <summary>
    /// Verifica si una fecha está dentro del rango (inclusive).
    /// </summary>
    public bool Contains(DateTime fecha)
    {
        var fechaDate = fecha.Date;
        return fechaDate >= FechaInicio && fechaDate <= FechaFin;
    }

    /// <summary>
    /// Verifica si este rango se superpone con otro.
    /// </summary>
    public bool Overlaps(DateRange other)
    {
        return FechaInicio <= other.FechaFin && other.FechaInicio <= FechaFin;
    }

    /// <summary>
    /// Verifica si el rango ya pasó (fecha fin anterior a hoy).
    /// </summary>
    public bool HasPassed()
    {
        return FechaFin < DateTime.UtcNow.Date;
    }

    /// <summary>
    /// Verifica si el rango está en curso (hoy está dentro del rango).
    /// </summary>
    public bool IsCurrent()
    {
        var hoy = DateTime.UtcNow.Date;
        return hoy >= FechaInicio && hoy <= FechaFin;
    }

    /// <summary>
    /// Verifica si el rango es futuro (fecha inicio posterior a hoy).
    /// </summary>
    public bool IsFuture()
    {
        return FechaInicio > DateTime.UtcNow.Date;
    }

    /// <summary>
    /// Componentes para igualdad del Value Object.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FechaInicio;
        yield return FechaFin;
    }

    /// <summary>
    /// Representación en cadena del rango.
    /// </summary>
    public override string ToString() =>
        $"{FechaInicio:dd/MM/yyyy} - {FechaFin:dd/MM/yyyy} ({GetDurationInDays()} días)";
}

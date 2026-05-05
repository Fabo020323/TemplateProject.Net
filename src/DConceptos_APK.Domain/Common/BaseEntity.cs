namespace DConceptos_APK.Domain.Common;

/// <summary>
/// Clase base abstracta para todas las entidades del dominio.
/// Proporciona identidad (Id) y timestamps automáticos.
/// </summary>
/// <remarks>
/// ¿Para qué sirve?
/// - Evita repetir propiedades comunes en cada entidad
/// - Garantiza que todas las entidades tengan Id y timestamps
/// - Facilita operaciones genéricas en repositorios
///
/// ¿Por qué abstracta?
/// - No se instancia directamente, solo las entidades derivadas
/// </remarks>
public abstract class BaseEntity
{
    /// <summary>
    /// Identificador único de la entidad.
    /// </summary>
    /// <remarks>
    /// Setter privado: Solo la entidad puede modificar su propio Id.
    /// Esto previene modificaciones accidentales desde fuera.
    /// </remarks>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Fecha y hora de creación de la entidad (UTC).
    /// </summary>
    /// <remarks>
    /// Se establece automáticamente en el constructor.
    /// Inmutable después de la creación.
    /// </remarks>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Fecha y hora de última actualización (UTC).
    /// </summary>
    /// <remarks>
    /// Se actualiza automáticamente cuando se modifica la entidad.
    /// Infrastructure (DbContext) se encarga de esto.
    /// </remarks>
    public DateTime? UpdatedAt { get; protected set; }

    /// <summary>
    /// Lista privada de eventos del dominio.
    /// </summary>
    /// <remarks>
    /// Los eventos se acumulan durante operaciones de negocio
    /// y se publican después de guardar en la base de datos.
    /// </remarks>
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Eventos del dominio pendientes de publicación (solo lectura).
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Constructor protegido. Solo entidades derivadas pueden llamarlo.
    /// </summary>
    protected BaseEntity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Agrega un evento de dominio a la lista de eventos pendientes.
    /// </summary>
    /// <param name="domainEvent">Evento a agregar</param>
    /// <remarks>
    /// Los eventos se publican después de SaveChanges para garantizar
    /// consistencia (si falla el save, no se publican eventos).
    /// </remarks>
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Limpia todos los eventos de dominio pendientes.
    /// </summary>
    /// <remarks>
    /// Infrastructure llama esto después de publicar los eventos.
    /// </remarks>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Establece la fecha de creación. Llamado exclusivamente por Infrastructure (DbContext).
    /// </summary>
    public void SetCreatedAt(DateTime dateTime) => CreatedAt = dateTime;

    /// <summary>
    /// Establece la fecha de última modificación. Llamado exclusivamente por Infrastructure (DbContext).
    /// </summary>
    public void SetUpdatedAt(DateTime dateTime) => UpdatedAt = dateTime;

    /// <summary>
    /// Determina si dos entidades son iguales comparando sus Ids.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        // Entidades transitorias (sin Id asignado) no son iguales a nada
        if (Id == Guid.Empty || other.Id == Guid.Empty)
            return false;

        return Id == other.Id && GetType() == other.GetType();
    }

    /// <summary>
    /// Genera hash code basado en el Id de la entidad.
    /// </summary>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    /// <summary>
    /// Sobrecarga del operador == para comparación de entidades.
    /// </summary>
    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (left is null && right is null)
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    /// <summary>
    /// Sobrecarga del operador != para comparación de entidades.
    /// </summary>
    public static bool operator !=(BaseEntity? left, BaseEntity? right)
    {
        return !(left == right);
    }
}

namespace DConceptos_APK.Domain.Repositories;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.ValueObjects;

/// <summary>
/// Contrato de repositorio para la entidad User.
/// </summary>
/// <remarks>
/// ¿Por qué en Domain y no en Infrastructure?
/// - Domain define el CONTRATO (qué necesito)
/// - Infrastructure implementa el contrato (cómo lo hago)
/// - Esto permite que Domain no dependa de tecnologías (EF Core, Dapper, etc.)
///
/// Regla de DDD: Domain NO debe referenciar Infrastructure
/// </remarks>
public interface IUserRepository
{
    /// <summary>
    /// Obtiene un usuario por su Id.
    /// </summary>
    /// <param name="id">Id del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>User si existe, null si no existe</returns>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un usuario por su email.
    /// </summary>
    /// <param name="email">Email del usuario (Value Object)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>User si existe, null si no existe</returns>
    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe un usuario con el email especificado.
    /// </summary>
    /// <param name="email">Email a verificar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>True si existe, false si no</returns>
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los usuarios del sistema.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de usuarios</returns>
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene usuarios paginados con filtros opcionales.
    /// </summary>
    /// <param name="page">Número de página (inicia en 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="searchTerm">Término de búsqueda (nombre o email)</param>
    /// <param name="role">Filtro por rol</param>
    /// <param name="isActive">Filtro por estado activo</param>
    /// <param name="createdFrom">Filtro por fecha de creación desde</param>
    /// <param name="createdTo">Filtro por fecha de creación hasta</param>
    /// <param name="sortBy">Campo por el cual ordenar</param>
    /// <param name="sortDescending">Orden descendente</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada de usuarios y total de registros</returns>
    Task<(IReadOnlyList<User> Users, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? role = null,
        bool? isActive = null,
        DateTime? createdFrom = null,
        DateTime? createdTo = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega un nuevo usuario al repositorio.
    /// </summary>
    /// <param name="usuario">User a agregar</param>
    /// <remarks>
    /// No devuelve Task porque la operación es en memoria.
    /// Los cambios se persisten cuando se llama a UnitOfWork.SaveChangesAsync()
    /// </remarks>
    void Add(User usuario);

    /// <summary>
    /// Actualiza un usuario existente.
    /// </summary>
    /// <param name="usuario">User a actualizar</param>
    void Update(User usuario);

    /// <summary>
    /// Elimina un usuario del repositorio.
    /// </summary>
    /// <param name="usuario">User a eliminar</param>
    /// <remarks>
    /// En la práctica, preferimos desactivar usuarios en lugar de eliminarlos.
    /// Usar usuario.Desactivar() en su lugar.
    /// </remarks>
    void Remove(User usuario);
}

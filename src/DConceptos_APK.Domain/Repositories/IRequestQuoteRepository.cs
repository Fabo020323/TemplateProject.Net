namespace DConceptos_APK.Domain.Repositories;

using DConceptos_APK.Domain.Entities;

/// <summary>
/// Repositorio para gestionar operaciones de solicitudes de cotización.
/// </summary>
public interface IRequestQuoteRepository
{
    /// <summary>
    /// Agrega una nueva solicitud de cotización.
    /// </summary>
    void Add(RequestQuote requestQuote);
    
    /// <summary>
    /// Obtiene una solicitud por su número de referencia.
    /// </summary>
    Task<RequestQuote?> GetByReferenceNumberAsync(string referenceNumber, CancellationToken ct);

    /// <summary>
    /// Obtiene una solicitud por su ID.
    /// </summary>
    Task<RequestQuote?> GetByIdAsync(Guid id, CancellationToken ct);
    
    /// <summary>
    /// Obtiene todas las solicitudes de cotización de un cliente específico.
    /// </summary>
    /// <param name="clientId">ID del cliente</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista de solicitudes ordenadas por fecha de creación (más reciente primero)</returns>
    Task<List<RequestQuote>> GetByClientIdAsync(Guid clientId, CancellationToken ct);
    
    /// <summary>
    /// Obtiene todas las solicitudes de cotización asignadas a un técnico específico.
    /// </summary>
    /// <param name="technicianId">ID del técnico</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista de solicitudes ordenadas por fecha de creación (más reciente primero)</returns>
    Task<List<RequestQuote>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken ct);
    /// <summary>
    /// Actualiza una solicitud de cotización existente.
    /// </summary>
    /// <param name="requestQuote">Solicitud de cotización a actualizar</param>
    void Update(RequestQuote requestQuote);

    /// <summary>
    /// Elimina una solicitud de cotización.
    /// </summary>
    /// <param name="requestQuote">Solicitud de cotización a eliminar</param>
    void Delete(RequestQuote requestQuote);

    /// <summary>
    /// Obtiene solicitudes paginadas con filtros opcionales.
    /// </summary>
    /// <param name="page">Número de página (inicia en 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="searchTerm">Término de búsqueda (número de referencia)</param>
    /// <param name="status">Filtro por estado</param>
    /// <param name="clientId">Filtro por cliente</param>
    /// <param name="sortBy">Campo por el cual ordenar</param>
    /// <param name="sortDescending">Orden descendente</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista paginada de solicitudes y total de registros</returns>
    Task<(IReadOnlyList<RequestQuote> RequestQuotes, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? status = null,
        Guid? clientId = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken ct = default);
}
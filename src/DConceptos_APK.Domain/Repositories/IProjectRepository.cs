using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;

namespace DConceptos_APK.Domain.Repositories;

public interface IProjectRepository
{
    void Add(Project project);
    void Update(Project project);
    void Delete(Project project);

    Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct);
    
    /// <summary>
    /// Verifica si existe un proyecto asociado a una solicitud de cotización específica.
    /// </summary>
    /// <param name="requestQuoteId">ID de la solicitud de cotización</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>True si existe al menos un proyecto asociado, false en caso contrario</returns>
    Task<bool> HasProjectByRequestQuoteIdAsync(Guid requestQuoteId, CancellationToken ct);
    
    /// <summary>
    /// Obtiene proyectos paginados con filtros opcionales.
    /// </summary>
    /// <returns>Tupla con lista de proyectos y total de registros</returns>
    Task<(List<Project> Projects, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? role,
        string? searchTerm,
        EstadoProyecto? estado,
        bool? isArchived,
        DateTime? createdFrom,
        DateTime? createdTo,
        string? sortBy,
        bool sortDescending,
        Guid? clientId,
        Guid? technicianId,
        CancellationToken ct);
    
}
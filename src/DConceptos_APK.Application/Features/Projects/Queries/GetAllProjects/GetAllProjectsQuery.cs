namespace DConceptos_APK.Application.Features.Projects.Queries.GetAllProjects;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Query para obtener todos los proyectos con paginación y filtros.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Permite filtrar por:
/// - Rol del usuario (Cliente, Tecnico, Admin, SuperAdmin)
/// - ID de cliente específico
/// - ID de técnico específico
/// - Término de búsqueda (ReferenceIdProject o Name)
/// - Estado del proyecto
/// - Si está archivado
/// - Fecha de creación
/// 
/// Soporta ordenamiento y paginación.
/// </remarks>
public sealed record GetAllProjectsQuery : IRequest<Result<PaginatedList<ProjectDto>>>
{
    /// <summary>
    /// Número de página (inicia en 1).
    /// </summary>
    public int Page { get; init; } = 1;
    
    /// <summary>
    /// Cantidad de elementos por página.
    /// </summary>
    public int PageSize { get; init; } = 10;
    
    /// <summary>
    /// Rol del usuario que solicita la consulta (para filtrado de acceso).
    /// Por defecto: Admin (si no se especifica, solo Admin y SuperAdmin pueden ver todos).
    /// </summary>
    public string? Role { get; init; }
    
    /// <summary>
    /// Término de búsqueda (busca en ReferenceIdProject y Name).
    /// </summary>
    public string? SearchTerm { get; init; }
    
    /// <summary>
    /// Filtro por estado del proyecto.
    /// </summary>
    public EstadoProyecto? Estado { get; init; }
    
    /// <summary>
    /// Filtro por proyectos archivados.
    /// null = todos, true = solo archivados, false = solo activos.
    /// </summary>
    public bool? IsArchived { get; init; }
    
    /// <summary>
    /// Filtro por fecha de creación desde.
    /// </summary>
    public DateTime? CreatedFrom { get; init; }
    
    /// <summary>
    /// Filtro por fecha de creación hasta.
    /// </summary>
    public DateTime? CreatedTo { get; init; }
    
    /// <summary>
    /// Campo por el cual ordenar (CreatedAt, Name, Estado, UpdatedAt).
    /// </summary>
    public string? SortBy { get; init; }
    
    /// <summary>
    /// Si es true, ordena descendente. Si es false, ordena ascendente.
    /// </summary>
    public bool SortDescending { get; init; } = true;
    
    /// <summary>
    /// Filtro por ID de cliente específico.
    /// Útil para que Admin pueda ver proyectos de un cliente determinado.
    /// </summary>
    public Guid? ClientId { get; init; }
    
    /// <summary>
    /// Filtro por ID de técnico específico.
    /// Útil para que Admin pueda ver proyectos asignados a un técnico determinado.
    /// </summary>
    public Guid? TechnicianId { get; init; }
}

namespace DConceptos_APK.Application.Features.Users.Queries.GetAllUsers;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener todos los usuarios con paginación y filtros.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Permite filtrar por:
/// - Término de búsqueda (nombre o email)
/// - Rol
/// - Estado activo
/// 
/// Soporta ordenamiento y paginación.
/// </remarks>
public sealed record GetAllUsersQuery : IRequest<Result<PaginatedList<UserListDto>>>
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
    /// Término de búsqueda (busca en nombre y email).
    /// </summary>
    public string? SearchTerm { get; init; }
    
    /// <summary>
    /// Filtro por rol del usuario.
    /// </summary>
    public string? Role { get; init; }
    
    /// <summary>
    /// Filtro por estado activo.
    /// </summary>
    public bool? IsActive { get; init; }
    
    /// <summary>
    /// Filtro por fecha de creación desde (formato: yyyy-MM-dd).
    /// </summary>
    public DateTime? CreatedFrom { get; init; }
    
    /// <summary>
    /// Filtro por fecha de creación hasta (formato: yyyy-MM-dd).
    /// </summary>
    public DateTime? CreatedTo { get; init; }
    
    /// <summary>
    /// Campo por el cual ordenar (NombreCompleto, Email, FechaCreacion).
    /// </summary>
    public string? SortBy { get; init; }
    
    /// <summary>
    /// Si es true, ordena descendente. Si es false, ordena ascendente.
    /// </summary>
    public bool SortDescending { get; init; } = true;
}

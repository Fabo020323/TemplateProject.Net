namespace DConceptos_APK.Application.Features.PriceConfigurations.Queries.GetAllPriceConfigurations;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener todas las configuraciones de precio con paginación y filtros.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Permite filtrar por:
/// - Término de búsqueda (nombre de la configuración)
/// 
/// Soporta ordenamiento y paginación.
/// </remarks>
public sealed record GetAllPriceConfigurationsQuery : IRequest<Result<PaginatedList<PriceConfigurationDto>>>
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
    /// Término de búsqueda (busca en nombre de la configuración).
    /// </summary>
    public string? SearchTerm { get; init; }
    
    /// <summary>
    /// Campo por el cual ordenar (Name, Price, CreatedAt).
    /// </summary>
    public string? SortBy { get; init; }
    
    /// <summary>
    /// Si es true, ordena descendente. Si es false, ordena ascendente.
    /// </summary>
    public bool SortDescending { get; init; } = true;
}

namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetAllRequestQuotes;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener todas las solicitudes de cotización con paginación y filtros.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Permite filtrar por:
/// - Término de búsqueda (número de referencia)
/// - Estado de la solicitud
/// 
/// Soporta ordenamiento y paginación.
/// </remarks>
public sealed record GetAllRequestQuotesQuery : IRequest<Result<PaginatedList<RequestQuoteDto>>>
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
    /// Término de búsqueda (busca en número de referencia).
    /// </summary>
    public string? SearchTerm { get; init; }
    
    /// <summary>
    /// Filtro por estado de la solicitud (Pendiente, EnRevision, Aprobada, Rechazada).
    /// </summary>
    public string? Status { get; init; }
    
    /// <summary>
    /// Filtro por cliente (ID del cliente).
    /// </summary>
    public Guid? ClientId { get; init; }
    
    /// <summary>
    /// Campo por el cual ordenar (ReferenceNumber, CreatedAt, Price, RequestState).
    /// </summary>
    public string? SortBy { get; init; }
    
    /// <summary>
    /// Si es true, ordena descendente. Si es false, ordena ascendente.
    /// </summary>
    public bool SortDescending { get; init; } = true;
}

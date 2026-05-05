namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByClient;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener todas las solicitudes de cotización de un cliente específico.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Retorna todas las solicitudes del cliente ordenadas por fecha de creación (más reciente primero).
/// 
/// Casos de uso:
/// - Cliente consulta su historial de solicitudes
/// - Panel de administración muestra solicitudes por cliente
/// </remarks>
public sealed record GetRequestQuotesByClientQuery(Guid ClientId) 
    : IRequest<Result<List<RequestQuoteDto>>>;

namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByTechnician;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener todas las solicitudes de cotización asignadas a un técnico específico.
/// </summary>
/// <remarks>
/// Patrón CQRS - Query (Solo lectura, no modifica datos).
/// 
/// Retorna todas las solicitudes asignadas al técnico ordenadas por fecha de creación (más reciente primero).
/// 
/// Casos de uso:
/// - Técnico consulta sus solicitudes asignadas
/// - Panel de administración muestra carga de trabajo de un técnico
/// </remarks>
public sealed record GetRequestQuotesByTechnicianQuery(Guid TechnicianId) 
    : IRequest<Result<List<RequestQuoteDto>>>;

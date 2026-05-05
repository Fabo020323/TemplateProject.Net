namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.DeleteRequestQuote;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using MediatR;

/// <summary>
/// Comando para eliminar una solicitud de cotización.
/// </summary>
/// <remarks>
/// Solo se puede eliminar una solicitud si:
/// - Está en estado Pendiente, EnRevision o Rechazada
/// - O si está Aprobada pero NO tiene ningún proyecto asociado
/// </remarks>
public sealed record DeleteRequestQuoteCommand(Guid RequestQuoteId) : IRequest<Result<MessageResponseDto>>;

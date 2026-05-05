namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateStateForRequestQuote;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Comando para actualizar el estado de una solicitud de cotización.
/// </summary>
public sealed record UpdateStateForRequestQuoteCommand(
    RequestState requestState, 
    Guid Id, 
    string? reason) : IRequest<Result<MessageResponseDto>>;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using DConceptos_APK.Domain.Exceptions;

namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateStateForRequestQuote;

/// <summary>
/// Handler para actualizar el estado de una solicitud de cotización.
/// </summary>
public sealed class UpdateStateForRequestQuoteHandler: 
    IRequestHandler<UpdateStateForRequestQuoteCommand, Result<MessageResponseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IRequestQuoteRepository _requestQuoteRepository;

    public UpdateStateForRequestQuoteHandler(
        IApplicationDbContext context, 
        IRequestQuoteRepository requestQuoteRepository)
    {
        _context = context;
        _requestQuoteRepository = requestQuoteRepository;
    }

    public async Task<Result<MessageResponseDto>> Handle(
        UpdateStateForRequestQuoteCommand request, 
        CancellationToken ct)
    {
        try
        {
            // 1. Obtener la solicitud de cotización
            var requestQuote = await _requestQuoteRepository.GetByIdAsync(request.Id, ct);
            if (requestQuote == null)
            {
                return Result<MessageResponseDto>.Failure(
                    Error.NotFound("REQUEST_QUOTE_NOT_FOUND", "La solicitud de cotización no ha sido encontrada"));
            }

            // 2. Actualizar estado según el caso
            string message;
            switch (request.requestState)
            {
                case RequestState.Aprobada:
                    requestQuote.Approve();
                    message = "La solicitud ha sido aprobada con éxito";
                    break;
                    
                case RequestState.EnRevision:
                    requestQuote.MarkAsInReview();
                    message = "La solicitud se encuentra en revisión";
                    break;
                    
                case RequestState.Rechazada:
                    // Validar que se proporcione una razón
                    if (string.IsNullOrWhiteSpace(request.reason))
                    {
                        return Result<MessageResponseDto>.Failure(
                            Error.Validation(
                                "REQUEST_QUOTE_REJECTION_REASON_REQUIRED",
                                "Debe proporcionar una razón para rechazar la solicitud"));
                    }
                    requestQuote.Reject(request.reason);
                    message = $"La solicitud ha sido rechazada. Razón: {request.reason}";
                    break;
                    
                case RequestState.Pendiente:
                    return Result<MessageResponseDto>.Failure(
                        Error.Validation(
                            "REQUEST_QUOTE_INVALID_STATE_TRANSITION",
                            "No se puede cambiar manualmente a estado Pendiente"));
                    
                default:
                    return Result<MessageResponseDto>.Failure(
                        Error.Validation(
                            "REQUEST_QUOTE_INVALID_STATE",
                            $"El estado {request.requestState} no es válido"));
            }

            // 3. Actualizar y guardar cambios
            _context.RequestQuotes.Update(requestQuote);
            await _context.SaveChangesAsync(ct);

            // 4. Retornar respuesta exitosa
            return Result<MessageResponseDto>.Success(
                new MessageResponseDto { Message = message });
        }
        catch (InvalidValueException ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.BusinessRule("REQUEST_QUOTE_INVALID_STATE_TRANSITION", ex.Message));
        }
        catch (Exception ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(
                    "REQUEST_QUOTE_UPDATE_STATE_ERROR", 
                    $"Error al actualizar el estado de la solicitud de cotización: {ex.Message}"));
        }
    }
    
}
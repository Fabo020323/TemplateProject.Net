using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Repositories;
using MediatR;

namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateRequestQuote;

public class UpdateRequestQuoteHandler: IRequestHandler<UpdateRequestQuoteCommand, Result<MessageResponseDto>>
{
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IMapper _mapper;
    private readonly IApplicationDbContext _context;

    public UpdateRequestQuoteHandler(IRequestQuoteRepository requestQuoteRepository, IMapper mapper, IApplicationDbContext context)
    {
        _requestQuoteRepository = requestQuoteRepository;
        _mapper = mapper;
        _context = context;
    }

    public async Task<Result<MessageResponseDto>> Handle(UpdateRequestQuoteCommand request, CancellationToken ct)
    {
        try
        {
            var requestQuote = await _requestQuoteRepository.GetByIdAsync(request.Id, ct);
            if(requestQuote == null)
            {
                return Result<MessageResponseDto>.Failure(Error.
                    NotFound("REQUEST_QUOTE_NOT_FOUND", "La solicitud de cotización no fue encontrada."));
            }

            requestQuote.UpdateEverithing(
                request.Topic, 
                request.Price, 
                request.Place, 
                request.Local, 
                request.Space, 
                request.Ubication, 
                request.ArchitecturalStyle, 
                request.Specialities, 
                request.Phases, 
                request.ReferenceImage, 
                request.Technician,
                request.InspectedByTechnician);
            
            _requestQuoteRepository.Update(requestQuote);
            await _context.SaveChangesAsync(ct);

            return Result<MessageResponseDto>.Success(new MessageResponseDto
            {
                Message = "Solicitud de cotización actualizada exitosamente."
            });
        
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
                Error.Domain(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation("REQUEST_QUOTE_UPDATE_ERROR", $"Error al actualizar la solicitud de cotización: {ex.Message}"));
        }
    }
}
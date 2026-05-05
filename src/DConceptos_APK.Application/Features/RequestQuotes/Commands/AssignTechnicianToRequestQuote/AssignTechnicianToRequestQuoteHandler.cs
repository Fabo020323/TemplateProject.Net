using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common.Interfaces;
using AutoMapper;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Repositories;
namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.AssignTechnicianToRequestQuote;

public sealed class AssignTechnicianToRequestQuoteHandler: 
    IRequestHandler<AssignTechnicianToRequestQuoteCommand, Result<RequestQuoteDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly  IUserRepository _userRepository;
    private readonly IRequestQuoteRepository _requestQuoteRepository;   

    public AssignTechnicianToRequestQuoteHandler(IApplicationDbContext context, IMapper mapper, IUserRepository userRepository, IRequestQuoteRepository requestQuoteRepository)
    {
        _context = context;
        _mapper = mapper;
        _userRepository = userRepository;
        _requestQuoteRepository = requestQuoteRepository;
    }
    
    public async Task<Result<RequestQuoteDto>> Handle( AssignTechnicianToRequestQuoteCommand request, CancellationToken ct)
    {
        try
        {
          // 1. Validar que el email existe
          var email = Email.Create(request.Email);
          var technician = await _userRepository.GetByEmailAsync(email, ct);
          if (technician == null)
          {
              return Result<RequestQuoteDto>.Failure(
                  Error.Validation("EMAIL_NOT_FOUND", "El correo electrónico proporcionado no existe."));
          }
          
          // 2. Obtener la solicitud de cotización
          var requestQuote = await _requestQuoteRepository.GetByReferenceNumberAsync(request.ReferenceNumbre, ct);
          if (requestQuote == null)
          {
              return Result<RequestQuoteDto>.Failure(
                  Error.Validation("REQUEST_QUOTE_NOT_FOUND", "La solicitud de cotización proporcionada no existe."));
          }
          
          // 3. Si la solicitud está en estado Pendiente, marcarla como EnRevision
          //    antes de asignar técnico (requisito de negocio)
          if (requestQuote.RequestState == Domain.Enums.RequestState.Pendiente)
          {
              requestQuote.MarkAsInReview();
          }
          
          // 4. Asignar técnico (las validaciones de negocio están en la entidad)
          requestQuote.AssignTechnician(technician);
          
          // 5. Guardar cambios
          _context.RequestQuotes.Update(requestQuote);
          await _context.SaveChangesAsync(ct);
          
          // 6. Retornar DTO
          var dto = _mapper.Map<RequestQuoteDto>(requestQuote);
          return Result<RequestQuoteDto>.Success(dto);
        }

        catch (InvalidValueException ex)
        {
            return Result<RequestQuoteDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<RequestQuoteDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<RequestQuoteDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<RequestQuoteDto>.Failure(
                Error.Validation("ASSIGN_TECHNICIAN_TO_REQUEST_QUOTE_ERROR", $"Error al asignar tecnico a la solicitud de cotización: {ex.Message}"));
        }
        
    }
}

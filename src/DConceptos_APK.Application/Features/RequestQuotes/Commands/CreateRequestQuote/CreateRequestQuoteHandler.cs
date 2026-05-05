namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.CreateRequestQuote;
using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Application.Common.Interfaces;

public class CreateRequestQuoteHandler: IRequestHandler<CreateRequestQuoteCommand, Result<RequestQuoteDto>>
{
    private readonly IMapper _mapper;
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IPricingService _pricingService;
    private readonly IApplicationDbContext _context;
    private readonly IFileManagementService _fileManagementService;

    public CreateRequestQuoteHandler(
        IMapper mapper, 
        IRequestQuoteRepository requestQuoteRepository, 
        IPricingService pricingService,
        IApplicationDbContext context,
        IFileManagementService fileManagementService)
    {
        _mapper = mapper;
        _requestQuoteRepository = requestQuoteRepository;
        _pricingService = pricingService;
        _context = context;
        _fileManagementService = fileManagementService;
    }

    public async Task<Result<RequestQuoteDto>> Handle(CreateRequestQuoteCommand request, CancellationToken ct)
    {
        try
        {
            // 1. Calcular precio usando el servicio de pricing
            var calculatedPrice = await _pricingService.CalculatePriceAsync(
                request.Topic,
                request.Space,
                request.SpecialityToBeHireds,
                request.ProjectPhases,
                request.ArchitecturalStyle,
                request.Ubication,
                ct);

            // 2. Validar que el precio sea válido
            if (calculatedPrice <= 0)
                return Result<RequestQuoteDto>.Failure(
                    Error.Validation("REQUEST_QUOTE_INVALID_PRICE", "El precio calculado debe ser mayor a 0"));

            // Generar URL presignada para la imagen de la Request si existe
            var imageRequestQuoteUrl = await _fileManagementService.GetPresignedUrlAsync(
                request.ReferenceImage,
                expiryInDays: 7,
                ct);    
            
            // 3. Crear la solicitud de cotización
            var requestQuote = RequestQuote.Create(
                request.Topic,
                request.Place,
                request.Local,
                request.Space,
                request.Ubication,
                request.ArchitecturalStyle,
                request.SpecialityToBeHireds,
                request.ProjectPhases,
                calculatedPrice,
                imageRequestQuoteUrl,
                request.Client);
            
            
            
            // 4. Guardar en BD
            _requestQuoteRepository.Add(requestQuote);
            await _context.SaveChangesAsync(ct);

            // 5. Mapear a DTO y retornar
            var requestQuoteDto = _mapper.Map<RequestQuoteDto>(requestQuote);

            
            return Result<RequestQuoteDto>.Success(requestQuoteDto);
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
                Error.Domain(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<RequestQuoteDto>.Failure(
                Error.Validation("REQUEST_QUOTE_CREATE_ERROR", $"Error al crear la solicitud de cotización: {ex.Message}"));
        }
    }
}
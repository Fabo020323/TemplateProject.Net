namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByTechnician;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar la consulta de solicitudes asignadas a un técnico.
/// </summary>
/// <remarks>
/// RESPONSABILIDADES:
/// 1. Validar que el técnico existe
/// 2. Obtener solicitudes asignadas desde el repositorio
/// 3. Mapear entidades a DTOs usando AutoMapper
/// 4. Retornar lista de solicitudes
/// 
/// FLUJO:
/// Query → QueryHandler → Repository → Database
///                ↓
///         AutoMapper (Entity → DTO)
///                ↓
///            Result
/// </remarks>
public sealed class GetRequestQuotesByTechnicianQueryHandler 
    : IRequestHandler<GetRequestQuotesByTechnicianQuery, Result<List<RequestQuoteDto>>>
{
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetRequestQuotesByTechnicianQueryHandler(
        IRequestQuoteRepository requestQuoteRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _requestQuoteRepository = requestQuoteRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<RequestQuoteDto>>> Handle(
        GetRequestQuotesByTechnicianQuery request,
        CancellationToken ct)
    {
        try
        {
            // 1. Validar que el técnico existe
            var technician = await _userRepository.GetByIdAsync(request.TechnicianId, ct);
            if (technician == null)
            {
                return Result<List<RequestQuoteDto>>.Failure(
                    Error.NotFound(
                        "TECHNICIAN_NOT_FOUND",
                        $"El técnico con ID {request.TechnicianId} no fue encontrado"));
            }

            // 2. Obtener todas las solicitudes asignadas al técnico
            var requestQuotes = await _requestQuoteRepository
                .GetByTechnicianIdAsync(request.TechnicianId, ct);

            // 3. Mapear entidades a DTOs
            var requestQuoteDtos = _mapper.Map<List<RequestQuoteDto>>(requestQuotes);

            // 4. Retornar resultado exitoso
            return Result<List<RequestQuoteDto>>.Success(requestQuoteDtos);
        }
        catch (Exception ex)
        {
            return Result<List<RequestQuoteDto>>.Failure(
                Error.Validation(
                    "REQUEST_QUOTES_RETRIEVAL_ERROR",
                    $"Error al obtener las solicitudes del técnico: {ex.Message}"));
        }
    }
}

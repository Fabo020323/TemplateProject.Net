namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByClient;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar la consulta de solicitudes por cliente.
/// </summary>
/// <remarks>
/// RESPONSABILIDADES:
/// 1. Validar que el cliente existe
/// 2. Obtener solicitudes desde el repositorio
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
public sealed class GetRequestQuotesByClientQueryHandler 
    : IRequestHandler<GetRequestQuotesByClientQuery, Result<List<RequestQuoteDto>>>
{
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetRequestQuotesByClientQueryHandler(
        IRequestQuoteRepository requestQuoteRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _requestQuoteRepository = requestQuoteRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<RequestQuoteDto>>> Handle(
        GetRequestQuotesByClientQuery request,
        CancellationToken ct)
    {
        try
        {
            // 1. Validar que el cliente existe
            var client = await _userRepository.GetByIdAsync(request.ClientId, ct);
            if (client == null)
            {
                return Result<List<RequestQuoteDto>>.Failure(
                    Error.NotFound(
                        "CLIENT_NOT_FOUND",
                        $"El cliente con ID {request.ClientId} no fue encontrado"));
            }

            // 2. Obtener todas las solicitudes del cliente
            var requestQuotes = await _requestQuoteRepository
                .GetByClientIdAsync(request.ClientId, ct);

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
                    $"Error al obtener las solicitudes del cliente: {ex.Message}"));
        }
    }
}

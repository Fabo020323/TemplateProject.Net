namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetAllRequestQuotes;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar la consulta de todas las solicitudes de cotización con paginación.
/// </summary>
public sealed class GetAllRequestQuotesQueryHandler 
    : IRequestHandler<GetAllRequestQuotesQuery, Result<PaginatedList<RequestQuoteDto>>>
{
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IMapper _mapper;

    public GetAllRequestQuotesQueryHandler(
        IRequestQuoteRepository requestQuoteRepository,
        IMapper mapper)
    {
        _requestQuoteRepository = requestQuoteRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<RequestQuoteDto>>> Handle(
        GetAllRequestQuotesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Obtener solicitudes paginadas desde el repositorio
            var (requestQuotes, totalCount) = await _requestQuoteRepository.GetPaginatedAsync(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.Status,
                request.ClientId,
                request.SortBy,
                request.SortDescending,
                cancellationToken);

            // Mapear entidades a DTOs
            var requestQuoteDtos = _mapper.Map<List<RequestQuoteDto>>(requestQuotes);

            // Calcular total de páginas
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // Crear resultado paginado
            var paginatedResult = new PaginatedList<RequestQuoteDto>(
                requestQuoteDtos,
                totalCount,
                request.Page,
                totalPages);

            return Result<PaginatedList<RequestQuoteDto>>.Success(paginatedResult);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<RequestQuoteDto>>.Failure(
                Error.Validation(
                    "REQUEST_QUOTES_RETRIEVAL_ERROR",
                    $"Error al obtener las solicitudes de cotización: {ex.Message}"));
        }
    }
}

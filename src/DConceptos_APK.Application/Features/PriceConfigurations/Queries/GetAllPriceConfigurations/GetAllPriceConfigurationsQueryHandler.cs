namespace DConceptos_APK.Application.Features.PriceConfigurations.Queries.GetAllPriceConfigurations;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar la consulta de todas las configuraciones de precio con paginación.
/// </summary>
public sealed class GetAllPriceConfigurationsQueryHandler 
    : IRequestHandler<GetAllPriceConfigurationsQuery, Result<PaginatedList<PriceConfigurationDto>>>
{
    private readonly IPriceConfigurationRepository _priceConfigurationRepository;
    private readonly IMapper _mapper;

    public GetAllPriceConfigurationsQueryHandler(
        IPriceConfigurationRepository priceConfigurationRepository,
        IMapper mapper)
    {
        _priceConfigurationRepository = priceConfigurationRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<PriceConfigurationDto>>> Handle(
        GetAllPriceConfigurationsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Obtener configuraciones paginadas desde el repositorio
            var (configurations, totalCount) = await _priceConfigurationRepository.GetPaginatedAsync(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.SortBy,
                request.SortDescending,
                cancellationToken);

            // Mapear entidades a DTOs
            var configurationDtos = _mapper.Map<List<PriceConfigurationDto>>(configurations);

            // Calcular total de páginas
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // Crear resultado paginado
            var paginatedResult = new PaginatedList<PriceConfigurationDto>(
                configurationDtos,
                totalCount,
                request.Page,
                totalPages);

            return Result<PaginatedList<PriceConfigurationDto>>.Success(paginatedResult);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<PriceConfigurationDto>>.Failure(
                Error.Validation(
                    "PRICE_CONFIGURATIONS_RETRIEVAL_ERROR",
                    $"Error al obtener las configuraciones de precio: {ex.Message}"));
        }
    }
}

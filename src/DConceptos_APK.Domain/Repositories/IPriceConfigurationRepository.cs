namespace DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.Entities;

public interface IPriceConfigurationRepository  
{
    Task<PriceConfiguration?> GetByNameAsync(string name);
    Task<PriceConfiguration?> GetByIdAsync(Guid id);
    void UpdatePrice(PriceConfiguration priceConfiguration);

    /// <summary>
    /// Obtiene configuraciones de precio paginadas con filtros opcionales.
    /// </summary>
    /// <param name="page">Número de página (inicia en 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="searchTerm">Término de búsqueda (nombre)</param>
    /// <param name="sortBy">Campo por el cual ordenar</param>
    /// <param name="sortDescending">Orden descendente</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada de configuraciones y total de registros</returns>
    Task<(IReadOnlyList<PriceConfiguration> Configurations, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken cancellationToken = default);
}
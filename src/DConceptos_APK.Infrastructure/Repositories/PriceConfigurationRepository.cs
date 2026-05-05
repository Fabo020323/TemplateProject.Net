namespace DConceptos_APK.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Persistence;

public class PriceConfigurationRepository : IPriceConfigurationRepository
{
    private readonly ApplicationDbContext _context;

    public PriceConfigurationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PriceConfiguration?> GetByIdAsync(Guid id)
    {
        return await _context.PriceConfigurations.FirstOrDefaultAsync(pc => pc.Id == id);
    }
    public async Task<PriceConfiguration?> GetByNameAsync(string name)
    {
        return await _context.PriceConfigurations.FirstOrDefaultAsync(pc => pc.Name == name);
    }


    public void UpdatePrice(PriceConfiguration priceConfiguration)
    {
        _context.PriceConfigurations.Update(priceConfiguration);
    }

    public async Task<(IReadOnlyList<PriceConfiguration> Configurations, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PriceConfigurations.AsQueryable();

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(pc => 
                pc.Name.ToLower().Contains(lowerSearchTerm));
        }

        // Obtener total de registros (antes de paginación)
        var totalCount = await query.CountAsync(cancellationToken);

        // Aplicar ordenamiento
        query = sortBy?.ToLower() switch
        {
            "name" => sortDescending 
                ? query.OrderByDescending(pc => pc.Name)
                : query.OrderBy(pc => pc.Name),
            "price" => sortDescending 
                ? query.OrderByDescending(pc => pc.Price)
                : query.OrderBy(pc => pc.Price),
            "createdat" => sortDescending 
                ? query.OrderByDescending(pc => pc.CreatedAt)
                : query.OrderBy(pc => pc.CreatedAt),
            _ => sortDescending 
                ? query.OrderByDescending(pc => pc.Name)
                : query.OrderBy(pc => pc.Name)
        };

        // Aplicar paginación
        var configurations = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return (configurations, totalCount);
    }
}
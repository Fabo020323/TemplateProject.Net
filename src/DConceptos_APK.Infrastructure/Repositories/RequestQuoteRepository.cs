namespace DConceptos_APK.Infrastructure.Repositories;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Implementación del repositorio de solicitudes de cotización.
/// </summary>
public class RequestQuoteRepository : IRequestQuoteRepository
{
    private readonly ApplicationDbContext _context;

    public RequestQuoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(RequestQuote requestQuote)
    {
        _context.RequestQuotes.Add(requestQuote);
    }
    
    public async Task<RequestQuote?> GetByReferenceNumberAsync(string referenceNumber, CancellationToken ct)
    {
        return await _context.RequestQuotes
            .Include(rq => rq.Cliente)          // Eager loading del cliente
            .Include(rq => rq.Technical)        // Eager loading del técnico
            .FirstOrDefaultAsync(rq => rq.ReferenceNumber == referenceNumber, ct);
    }

    public async Task<RequestQuote?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.RequestQuotes.
        Include(rq => rq.Cliente).FirstOrDefaultAsync(rq => rq.Id == id , ct);
    }

    /// <summary>
    /// Obtiene todas las solicitudes de un cliente específico.
    /// </summary>
    /// <remarks>
    /// Incluye las relaciones de Cliente y Technical para evitar lazy loading.
    /// Ordena por fecha de creación descendente (más recientes primero).
    /// </remarks>
    public async Task<List<RequestQuote>> GetByClientIdAsync(Guid clientId, CancellationToken ct)
    {
        return await _context.RequestQuotes
            .Include(rq => rq.Cliente)          // Eager loading del cliente
            .Include(rq => rq.Technical)        // Eager loading del técnico
            .Where(rq => rq.Cliente.Id == clientId)
            .OrderByDescending(rq => rq.CreatedAt)  // Más recientes primero
            .AsNoTracking()                     // Sin tracking para mejor performance en queries
            .ToListAsync(ct);
    }

    /// <summary>
    /// Obtiene todas las solicitudes asignadas a un técnico específico.
    /// </summary>
    /// <remarks>
    /// Incluye las relaciones de Cliente y Technical para evitar lazy loading.
    /// Ordena por fecha de creación descendente (más recientes primero).
    /// Solo retorna solicitudes que tienen técnico asignado (Technical != null).
    /// </remarks>
    public async Task<List<RequestQuote>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken ct)
    {
        return await _context.RequestQuotes
            .Include(rq => rq.Cliente)          // Eager loading del cliente
            .Include(rq => rq.Technical)        // Eager loading del técnico
            .Where(rq => rq.Technical != null && rq.Technical.Id == technicianId)
            .OrderByDescending(rq => rq.CreatedAt)  // Más recientes primero
            .AsNoTracking()                     // Sin tracking para mejor performance en queries
            .ToListAsync(ct);
    }

    public void Update(RequestQuote requestQuote)
    {
        _context.RequestQuotes.Update(requestQuote);
    }

    public void Delete(RequestQuote requestQuote)
    {
        _context.RequestQuotes.Remove(requestQuote);
    }

    public async Task<(IReadOnlyList<RequestQuote> RequestQuotes, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? status = null,
        Guid? clientId = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken ct = default)
    {
        var query = _context.RequestQuotes
            .Include(rq => rq.Cliente)
            .Include(rq => rq.Technical)
            .AsQueryable();

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(rq => 
                rq.ReferenceNumber.ToLower().Contains(lowerSearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<RequestState>(status, out var statusEnum))
        {
            query = query.Where(rq => rq.RequestState == statusEnum);
        }

        if (clientId.HasValue)
        {
            query = query.Where(rq => rq.Cliente.Id == clientId.Value);
        }

        // Obtener total de registros (antes de paginación)
        var totalCount = await query.CountAsync(ct);

        // Aplicar ordenamiento
        query = sortBy?.ToLower() switch
        {
            "referencenumber" => sortDescending 
                ? query.OrderByDescending(rq => rq.ReferenceNumber)
                : query.OrderBy(rq => rq.ReferenceNumber),
            "createdat" => sortDescending 
                ? query.OrderByDescending(rq => rq.CreatedAt)
                : query.OrderBy(rq => rq.CreatedAt),
            "price" => sortDescending 
                ? query.OrderByDescending(rq => rq.Price)
                : query.OrderBy(rq => rq.Price),
            "requeststate" => sortDescending 
                ? query.OrderByDescending(rq => rq.RequestState)
                : query.OrderBy(rq => rq.RequestState),
            _ => sortDescending 
                ? query.OrderByDescending(rq => rq.CreatedAt)
                : query.OrderBy(rq => rq.CreatedAt)
        };

        // Aplicar paginación
        var requestQuotes = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(ct);

        return (requestQuotes, totalCount);
    }
}
namespace DConceptos_APK.Infrastructure.Repositories;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

public class ProjectRepository: IProjectRepository
{
    private readonly IApplicationDbContext _context;

    public ProjectRepository(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public void Add(Project project)
    {
        _context.Projects.Add(project);   
    }

    public void Update(Project project)
    {
        _context.Projects.Update(project);
    }

    public void Delete(Project project)
    {
        _context.Projects.Remove(project);
    }

    public async Task<Project?> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        return await _context.Projects
            .Include(p => p.Phases)
                .ThenInclude(ph => ph.SubPhases)
            .FirstOrDefaultAsync(p => p.Id == Id, ct);
    }

    public async Task<bool> HasProjectByRequestQuoteIdAsync(Guid requestQuoteId, CancellationToken ct = default)
    {
        return await _context.Projects
            .AnyAsync(p => p.RequestQuoteId == requestQuoteId, ct);
    }
    
    public async Task<(List<Project> Projects, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? role,
        string? searchTerm,
        EstadoProyecto? estado,
        bool? isArchived,
        DateTime? createdFrom,
        DateTime? createdTo,
        string? sortBy,
        bool sortDescending,
        Guid? clientId,
        Guid? technicianId,
        CancellationToken ct)
    {
        var query = _context.Projects
            .Include(p => p.Phases)
                .ThenInclude(ph => ph.SubPhases)
            .AsQueryable();

        // NOTA: El filtro por Role se maneja en el Controller con autorización dinámica
        // Aquí solo aplicamos filtros de datos
        
        // Filtro por Cliente específico (requiere JOIN con RequestQuotes)
        if (clientId.HasValue)
        {
            query = query.Where(p => _context.RequestQuotes
                .Any(rq => rq.Id == p.RequestQuoteId && rq.Cliente.Id == clientId.Value));
        }
        
        // Filtro por Técnico específico (requiere JOIN con RequestQuotes)
        if (technicianId.HasValue)
        {
            query = query.Where(p => _context.RequestQuotes
                .Any(rq => rq.Id == p.RequestQuoteId && rq.Technical != null && rq.Technical.Id == technicianId.Value));
        }
        
        // Filtro por búsqueda (ReferenceIdProject o Name)
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(p => 
                p.ReferenceIdProject.ToLower().Contains(lowerSearchTerm) ||
                p.Name.ToLower().Contains(lowerSearchTerm));
        }

        // Filtro por estado
        if (estado.HasValue)
        {
            query = query.Where(p => p.Estado == estado.Value);
        }

        // Filtro por archivado
        if (isArchived.HasValue)
        {
            query = query.Where(p => p.IsArchived == isArchived.Value);
        }

        // Filtro por fecha de creación desde
        if (createdFrom.HasValue)
        {
            query = query.Where(p => p.CreatedAt >= createdFrom.Value);
        }

        // Filtro por fecha de creación hasta
        if (createdTo.HasValue)
        {
            // Incluir todo el día
            var endOfDay = createdTo.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(p => p.CreatedAt <= endOfDay);
        }

        // Obtener total de registros (antes de paginación)
        var totalCount = await query.CountAsync(ct);

        // Aplicar ordenamiento
        query = sortBy?.ToLower() switch
        {
            "name" => sortDescending 
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),
            "estado" => sortDescending 
                ? query.OrderByDescending(p => p.Estado)
                : query.OrderBy(p => p.Estado),
            "updatedat" => sortDescending 
                ? query.OrderByDescending(p => p.UpdatedAt)
                : query.OrderBy(p => p.UpdatedAt),
            _ => sortDescending // Default: CreatedAt
                ? query.OrderByDescending(p => p.CreatedAt)
                : query.OrderBy(p => p.CreatedAt)
        };

        // Aplicar paginación
        var projects = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (projects, totalCount);
    }

}

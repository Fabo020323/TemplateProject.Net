namespace DConceptos_APK.Infrastructure.Repositories;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

public class UserRepository: IUserRepository
{
    private readonly IApplicationDbContext _context;

    public UserRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == email.Value, cancellationToken);
    }

    public async Task<bool> 
    ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(u => u.Email.Value == email.Value, cancellationToken); 
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.ToListAsync(cancellationToken);
    }

    public void Add(User usuario)
    {
        _context.Users.Add(usuario);
    }

    public  void Update(User usuario)
    {
        _context.Users.Update(usuario);
    }
   

    public void Remove(User usuario)
    {
        _context.Users.Remove(usuario);
    }

    public async Task<(IReadOnlyList<User> Users, int TotalCount)> GetPaginatedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        string? role = null,
        bool? isActive = null,
        DateTime? createdFrom = null,
        DateTime? createdTo = null,
        string? sortBy = null,
        bool sortDescending = true,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Users.AsQueryable();

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(u => 
                u.NombreCompleto.Value.ToLower().Contains(lowerSearchTerm) ||
                u.Email.Value.ToLower().Contains(lowerSearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<RolUser>(role, out var rolEnum))
        {
            query = query.Where(u => u.Rol == rolEnum);
        }

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        if (createdFrom.HasValue)
        {
            query = query.Where(u => u.CreatedAt >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            var endOfDay = createdTo.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(u => u.CreatedAt <= endOfDay);
        }

        // Obtener total de registros (antes de paginación)
        var totalCount = await query.CountAsync(cancellationToken);

        // Aplicar ordenamiento
        query = sortBy?.ToLower() switch
        {
            "nombrecompleto" => sortDescending 
                ? query.OrderByDescending(u => u.NombreCompleto.Value)
                : query.OrderBy(u => u.NombreCompleto.Value),
            "email" => sortDescending 
                ? query.OrderByDescending(u => u.Email.Value)
                : query.OrderBy(u => u.Email.Value),
            "fechacreacion" => sortDescending 
                ? query.OrderByDescending(u => u.CreatedAt)
                : query.OrderBy(u => u.CreatedAt),
            _ => sortDescending 
                ? query.OrderByDescending(u => u.CreatedAt)
                : query.OrderBy(u => u.CreatedAt)
        };

        // Aplicar paginación
        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return (users, totalCount);
    }
}
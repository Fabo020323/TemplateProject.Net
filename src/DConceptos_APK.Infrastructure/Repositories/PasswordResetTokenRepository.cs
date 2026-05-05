namespace DConceptos_APK.Infrastructure.Repositories;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public sealed class PasswordResetTokenRepository: IPasswordResetTokenRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PasswordResetToken?>GetByTokenAsync(string token, CancellationToken ct)
    {
        return await _context.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.Token == token, ct);
    }

    public async Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return await _context.PasswordResetTokens.Where(t => t.UserId == userId 
        && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow).ToListAsync(ct);
    }

    public void Add(PasswordResetToken token)
    {
        _context.PasswordResetTokens.Add(token);
    }
    public void Update(PasswordResetToken token)
    {
        _context.PasswordResetTokens.Update(token);
    }

    public async Task InvalidateAllActiveTokensAsync(Guid userId, CancellationToken ct)
    {
        var activeTokens = _context.PasswordResetTokens.Where(t => t.UserId == userId 
        && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);

        foreach(var token in activeTokens)
        {
            token.MarkUsed();
            _context.PasswordResetTokens.Update(token);
        }

        await Task.CompletedTask;
    }

    public async Task DeleteExpiredTokensAsync(CancellationToken ct)
    {
        var expiredTokens = _context.PasswordResetTokens.Where(t => t.ExpiresAt <= DateTime.UtcNow);
        _context.PasswordResetTokens.RemoveRange(expiredTokens);
        await Task.CompletedTask;
    }

}
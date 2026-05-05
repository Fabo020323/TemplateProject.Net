using DConceptos_APK.Domain.Entities;
namespace DConceptos_APK.Domain.Repositories
{
    public interface IPasswordResetTokenRepository
    {
       /// <summary>
    /// Obtiene un token por su valor (string token).
    /// </summary>
    /// <param name="token">Token a buscar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Token encontrado o null</returns>
    Task<PasswordResetToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene tokens activos (no usados y no expirados) de un usuario.
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de tokens activos</returns>
    Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega un nuevo token al repositorio.
    /// </summary>
    /// <param name="token">Token a agregar</param>
    void Add(PasswordResetToken token);

    /// <summary>
    /// Actualiza un token existente (para marcarlo como usado).
    /// </summary>
    /// <param name="token">Token a actualizar</param>
    void Update(PasswordResetToken token);

    /// <summary>
    /// Invalida todos los tokens activos de un usuario.
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    Task InvalidateAllActiveTokensAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina tokens expirados de la base de datos (limpieza).
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación</param>
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
    }
}
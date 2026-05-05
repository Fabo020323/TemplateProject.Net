using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using DConceptos_APK.Domain.Entities;

namespace DConceptos_APK.Application.Common.Interfaces
{
    /// <summary>
    /// Interfaz que representa el contexto de base de datos de la aplicación.
    /// Abstrae EF Core DbContext para desacoplar Application de Infrastructure.
    /// </summary>
    public interface IApplicationDbContext
    {
        /// <summary>
        /// DbSet de usuarios.
        /// </summary>
        DbSet<User> Users { get; }
        
        /// <summary>
        /// DbSet de solicitudes de cotización.
        /// </summary>
        DbSet<RequestQuote> RequestQuotes { get; }
        
        /// <summary>
        /// DbSet de proyectos.
        /// </summary>
        DbSet<DConceptos_APK.Domain.Entities.Project> Projects { get; }

        /// <summary>
        /// Proporciona acceso a información y operaciones de base de datos.
        /// Utilizado por TransactionBehavior para crear ExecutionStrategy.
        /// </summary>
        DatabaseFacade Database { get; }

        /// <summary>
        /// Guarda todos los cambios realizados en el contexto a la base de datos.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación</param>
        /// <returns>Número de entidades afectadas</returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Inicia una transacción de base de datos explícita.
        /// Permite agrupar múltiples operaciones en una sola transacción ACID.
        /// Utilizado por TransactionBehavior.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación</param>
        /// <returns>Objeto de transacción que debe ser committed o rolled back</returns>
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
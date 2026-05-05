namespace DConceptos_APK.Application.Common.Behaviors;

using DConceptos_APK.Application.Common.Interfaces;
using MediatR;

/// <summary>
/// Behavior que envuelve Commands (operaciones de escritura) en transacciones de base de datos.
/// Asegura que todas las operaciones se completen exitosamente o se deshagan por completo (ACID).
/// NO se aplica a Queries (operaciones de solo lectura).
/// </summary>
/// <typeparam name="TRequest">Tipo del Command o Query</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta</typeparam>
/// <remarks>
/// ¿Por qué es importante?
/// 
/// Escenario sin TransactionBehavior:
/// 1. Handler guarda usuario en BD
/// 2. Handler envía email de bienvenida (falla aquí)
/// Problema: Usuario YA está en BD pero email no se envió → Inconsistencia
/// 
/// Escenario con TransactionBehavior:
/// 1. Behavior inicia transacción
/// 2. Handler guarda usuario (en transacción, NO committed aún)
/// 3. Handler envía email (falla aquí)
/// 4. Behavior detecta excepción y hace ROLLBACK
/// Resultado: Usuario NO se guarda, BD queda consistente ✅
/// </remarks>
public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IApplicationDbContext _context;

    public TransactionBehavior(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // FILTRO: Solo aplica a Commands (operaciones de escritura)
        // Las Queries (solo lectura) no necesitan transacciones
        if (IsQuery())
        {
            // Es una Query, ejecutar sin transacción
            return await next();
        }

        // Es un Command, envolver en transacción
        // IMPORTANTE: Usar ExecutionStrategy para compatibilidad con RetryOnFailure
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(
            state: (Next: next, Context: _context),
            operation: async (ctx, state, ct) =>
            {
                // PASO 1: Iniciar transacción de base de datos
                await using var transaction = await state.Context.BeginTransactionAsync(ct);

                try
                {
                    // PASO 2: Ejecutar el siguiente behavior o handler
                    var response = await state.Next();

                    // PASO 3: Si llegamos aquí sin excepciones, hacer COMMIT
                    // Esto persiste TODOS los cambios en la base de datos
                    await transaction.CommitAsync(ct);

                    return response;
                }
                catch
                {
                    // PASO 4: Si hubo alguna excepción, hacer ROLLBACK
                    // Esto DESHACE todos los cambios, la BD queda como estaba
                    await transaction.RollbackAsync(ct);

                    // Re-lanzar la excepción para que la capture el middleware
                    throw;
                }
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Determina si el request es una Query (solo lectura).
    /// </summary>
    /// <returns>True si es Query, False si es Command</returns>
    private static bool IsQuery()
    {
        // Convención: Queries tienen "Query" en el nombre del tipo
        // Ejemplo: GetUserByIdQuery, GetUsersQuery
        // Commands tienen "Command" en el nombre: CreateUserCommand, UpdateUserCommand
        return typeof(TRequest).Name.EndsWith("Query");
    }
}

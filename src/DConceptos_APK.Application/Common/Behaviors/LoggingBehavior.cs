namespace DConceptos_APK.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

/// <summary>
/// Behavior que registra cada Command/Query y su tiempo de ejecución.
/// Se ejecuta ANTES del ValidationBehavior.
/// </summary>
/// <typeparam name="TRequest">Tipo del Command o Query</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta</typeparam>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        // Log inicio del request
        _logger.LogInformation(
            "Ejecutando {RequestName} {@Request}",
            requestName,
            request);

        try
        {
            // Ejecutar el siguiente behavior o handler
            var response = await next();

            stopwatch.Stop();

            // Log éxito del request con tiempo de ejecución
            _logger.LogInformation(
                "Completado {RequestName} en {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            // Log error del request
            _logger.LogError(
                ex,
                "Error ejecutando {RequestName} después de {ElapsedMilliseconds}ms: {ErrorMessage}",
                requestName,
                stopwatch.ElapsedMilliseconds,
                ex.Message);

            throw;
        }
    }
}

namespace DConceptos_APK.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

/// <summary>
/// Behavior que registra advertencias si un Command/Query tarda demasiado.
/// Se ejecuta después de ValidationBehavior y antes del Handler.
/// </summary>
/// <typeparam name="TRequest">Tipo del Command o Query</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta</typeparam>
public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly Stopwatch _timer;

    /// <summary>
    /// Umbral de tiempo en milisegundos para considerar una operación lenta.
    /// Por defecto: 500ms (medio segundo).
    /// </summary>
    private const int LongRunningThresholdMs = 500;

    public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
        _timer = new Stopwatch();
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _timer.Start();

        // Ejecutar el siguiente behavior o handler
        var response = await next();

        _timer.Stop();

        var elapsedMilliseconds = _timer.ElapsedMilliseconds;

        // Si la operación tardó más del umbral, registrar advertencia
        if (elapsedMilliseconds > LongRunningThresholdMs)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogWarning(
                "⚠️ Long Running Request: {RequestName} ({ElapsedMilliseconds}ms) {@Request}",
                requestName,
                elapsedMilliseconds,
                request);
        }

        return response;
    }
}

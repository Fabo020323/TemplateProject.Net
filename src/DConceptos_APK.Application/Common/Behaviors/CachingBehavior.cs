namespace DConceptos_APK.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text;
using System.Text.Json;

/// <summary>
/// Behavior que cachea los resultados de Queries para mejorar el rendimiento.
/// Solo aplica a Queries que implementen ICacheableQuery.
/// NO aplica a Commands (operaciones de escritura).
/// </summary>
/// <typeparam name="TRequest">Tipo de la Query</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta</typeparam>
/// <remarks>
/// Ventajas del caché:
/// - Consulta a BD: ~50-200ms
/// - Consulta a caché: ~1-5ms (10-50x más rápido)
/// - Reduce carga en la base de datos
/// - Mejora experiencia del usuario
/// 
/// Uso:
/// 1. Marca tu Query con ICacheableQuery:
///    public record GetUserByIdQuery(Guid UserId) 
///        : IRequest&lt;Result&lt;UserDto&gt;&gt;, ICacheableQuery { }
/// 
/// 2. El behavior automáticamente:
///    - Busca en caché primero (cache hit = rápido)
///    - Si no está, ejecuta query y guarda en caché (cache miss)
///    - Expira después de un tiempo configurable
/// </remarks>
public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ICacheableQuery
{
    private readonly IDistributedCache _cache;

    /// <summary>
    /// Tiempo de expiración del caché en minutos.
    /// Por defecto: 5 minutos.
    /// </summary>
    private const int CacheExpirationMinutes = 5;

    public CachingBehavior(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // PASO 1: Generar una clave única para este request
        var cacheKey = GenerateCacheKey(request);

        // PASO 2: Intentar obtener del caché
        var cachedResponse = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedResponse))
        {
            // ✅ CACHE HIT: Encontramos los datos en caché
            // Deserializar y retornar (ultra rápido ~1-5ms)
            return JsonSerializer.Deserialize<TResponse>(cachedResponse)!;
        }

        // ❌ CACHE MISS: No está en caché, ejecutar query
        // PASO 3: Ejecutar el handler (lento ~50-200ms)
        var response = await next();

        // PASO 4: Guardar el resultado en caché para la próxima vez
        var serializedResponse = JsonSerializer.Serialize(response);

        var cacheOptions = new DistributedCacheEntryOptions
        {
            // El caché expira después de X minutos sin uso
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes),
            
            // También expira si no se accede en X minutos
            SlidingExpiration = TimeSpan.FromMinutes(CacheExpirationMinutes / 2)
        };

        await _cache.SetStringAsync(
            cacheKey,
            serializedResponse,
            cacheOptions,
            cancellationToken);

        return response;
    }

    /// <summary>
    /// Genera una clave única de caché basada en el tipo y parámetros del request.
    /// </summary>
    /// <param name="request">El request a cachear</param>
    /// <returns>Clave única para identificar este request en el caché</returns>
    /// <example>
    /// GetUserByIdQuery(UserId: "123...") 
    /// → "GetUserByIdQuery:a5b3c2d1..."
    /// </example>
    private static string GenerateCacheKey(TRequest request)
    {
        var requestName = typeof(TRequest).Name;
        var requestHash = GenerateHash(request);

        // Formato: "NombreDelQuery:HashDeLosParametros"
        return $"{requestName}:{requestHash}";
    }

    /// <summary>
    /// Genera un hash SHA256 de los parámetros del request.
    /// Mismo request = mismo hash = misma entrada de caché.
    /// </summary>
    private static string GenerateHash(TRequest request)
    {
        // Serializar el request a JSON
        var json = JsonSerializer.Serialize(request);
        var bytes = Encoding.UTF8.GetBytes(json);

        // Generar hash SHA256
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashBytes = sha256.ComputeHash(bytes);

        // Convertir a string (tomar primeros 16 caracteres para acortar)
        return Convert.ToBase64String(hashBytes)[..16];
    }
}

/// <summary>
/// Interfaz marcadora para indicar que una Query es cacheable.
/// Solo las Queries que implementen esta interfaz serán cacheadas.
/// </summary>
/// <remarks>
/// Uso en tu Query:
/// <code>
/// public record GetUserByIdQuery(Guid UserId) 
///     : IRequest&lt;Result&lt;UserDto&gt;&gt;, ICacheableQuery;
///     ↑ Hace que esta query sea cacheable
/// </code>
/// 
/// NO uses en:
/// - Commands (operaciones de escritura)
/// - Queries con datos que cambian frecuentemente
/// - Queries que requieren datos en tiempo real
/// </remarks>
public interface ICacheableQuery
{
    // Interfaz vacía (marker interface)
    // Solo sirve para identificar queries cacheables
}

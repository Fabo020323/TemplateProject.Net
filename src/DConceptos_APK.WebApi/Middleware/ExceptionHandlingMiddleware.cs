namespace DConceptos_APK.WebApi.Middleware;

using System.Text.Json;
using DConceptos_APK.Application.Common.Exceptions;
using DConceptos_APK.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Middleware global para capturar y manejar todas las excepciones no controladas.
/// Convierte excepciones de dominio e infraestructura en respuestas HTTP apropiadas.
/// </summary>
/// <remarks>
/// FLUJO DE EJECUCIÓN:
/// 
/// Request → CORS → Auth → Authorization → Controller → MediatR → Handler
///                                                                    ↓
///                                                         ¿Lanza excepción?
///                                                                    ↓
///                                              ExceptionHandlingMiddleware
///                                                                    ↓
///                                         Convierte a respuesta HTTP apropiada
///                                                                    ↓
///                                                   Response al cliente
/// 
/// TIPOS DE EXCEPCIONES MANEJADAS:
/// 
/// 1. EXCEPCIONES DE VALIDACIÓN (400 Bad Request):
///    - ValidationException → Errores de FluentValidation
///    - InvalidValueException → Value Objects inválidos
/// 
/// 2. EXCEPCIONES DE NEGOCIO (404, 422):
///    - NotFoundException → Recurso no encontrado
///    - BusinessRuleViolationException → Regla de negocio violada
/// 
/// 3. EXCEPCIONES DE INFRAESTRUCTURA (500, 503):
///    - DbUpdateException → Error de base de datos
///    - TimeoutException → Servicio no responde
///    - Exception genérica → Error inesperado
/// 
/// SEGURIDAD:
/// - En producción: Oculta detalles técnicos
/// - En desarrollo: Puede incluir stack trace (configurable)
/// - Logs completos en ambos entornos
/// </remarks>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Invoca el siguiente middleware en el pipeline.
    /// Si ocurre una excepción, la captura y maneja apropiadamente.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Ejecutar el siguiente middleware/handler
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log detallado del error
            _logger.LogError(ex,
                "Excepción no manejada en {Path}. Method: {Method}, User: {User}",
                context.Request.Path,
                context.Request.Method,
                context.User?.Identity?.Name ?? "Anonymous");

            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Convierte la excepción en una respuesta HTTP apropiada.
    /// </summary>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Evitar escribir respuesta si ya se envió
        if (context.Response.HasStarted)
        {
            _logger.LogWarning("No se puede escribir respuesta de error, HttpContext.Response ya inició");
            return;
        }

        context.Response.ContentType = "application/json";

        var (statusCode, errorCode, message) = exception switch
        {
            // ════════════════════════════════════════════════════════════════
            // EXCEPCIONES DE VALIDACIÓN (400 Bad Request)
            // ════════════════════════════════════════════════════════════════
            
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "VALIDATION_ERROR",
                JsonSerializer.Serialize(validationEx.Errors)
            ),
            
            InvalidValueException domainEx => (
                StatusCodes.Status400BadRequest,
                domainEx.ErrorCode,
                domainEx.Message
            ),
            
            InvalidEntityStateException stateEx => (
                StatusCodes.Status400BadRequest,
                stateEx.ErrorCode,
                stateEx.Message
            ),

            // ════════════════════════════════════════════════════════════════
            // EXCEPCIONES DE NEGOCIO (404, 422)
            // ════════════════════════════════════════════════════════════════
            
            NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                notFoundEx.ErrorCode,
                notFoundEx.Message
            ),
            
            BusinessRuleViolationException businessEx => (
                StatusCodes.Status422UnprocessableEntity,
                businessEx.ErrorCode,
                businessEx.Message
            ),

            // ════════════════════════════════════════════════════════════════
            // EXCEPCIONES DE DOMINIO GENÉRICAS (400)
            // ════════════════════════════════════════════════════════════════
            
            DomainException domainGenericEx => (
                StatusCodes.Status400BadRequest,
                domainGenericEx.ErrorCode,
                domainGenericEx.Message
            ),

            // ════════════════════════════════════════════════════════════════
            // EXCEPCIONES DE INFRAESTRUCTURA (500, 503)
            // ════════════════════════════════════════════════════════════════
            
            DbUpdateException dbEx => (
                StatusCodes.Status500InternalServerError,
                "DATABASE_ERROR",
                _environment.IsDevelopment()
                    ? $"Error en base de datos: {dbEx.InnerException?.Message ?? dbEx.Message}"
                    : "Error al acceder a la base de datos. Por favor, intente nuevamente."
            ),
            
            TimeoutException timeoutEx => (
                StatusCodes.Status503ServiceUnavailable,
                "SERVICE_TIMEOUT",
                "El servicio tardó demasiado en responder. Por favor, intente nuevamente."
            ),

            // ════════════════════════════════════════════════════════════════
            // EXCEPCIONES NO AUTORIZADAS (401, 403)
            // ════════════════════════════════════════════════════════════════
            
            UnauthorizedAccessException => (
                StatusCodes.Status403Forbidden,
                "ACCESS_DENIED",
                "No tiene permisos para acceder a este recurso"
            ),

            // ════════════════════════════════════════════════════════════════
            // CUALQUIER OTRA EXCEPCIÓN (500)
            // ════════════════════════════════════════════════════════════════
            
            _ => (
                StatusCodes.Status500InternalServerError,
                "INTERNAL_ERROR",
                _environment.IsDevelopment()
                    ? $"Error inesperado: {exception.Message}"
                    : "Ocurrió un error inesperado. Por favor, contacte al administrador."
            )
        };

        context.Response.StatusCode = statusCode;

        // Construir respuesta JSON
        var response = new
        {
            error = new
            {
                code = errorCode,
                message = message,
                // En desarrollo, incluir detalles adicionales
                details = _environment.IsDevelopment() 
                    ? new
                    {
                        type = exception.GetType().Name,
                        stackTrace = exception.StackTrace
                    }
                    : null
            }
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        };

        await context.Response.WriteAsJsonAsync(response, options);
    }
}

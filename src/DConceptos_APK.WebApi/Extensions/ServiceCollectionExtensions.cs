namespace DConceptos_APK.WebApi.Extensions;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

/// <summary>
/// Métodos de extensión para configurar servicios en IServiceCollection.
/// Agrupa configuración de servicios para mantener Program.cs limpio y organizado.
/// </summary>
/// <remarks>
/// PROPÓSITO:
/// - Encapsular configuración compleja de servicios
/// - Mantener Program.cs legible y conciso
/// - Facilitar reutilización de configuraciones
/// - Separar responsabilidades por funcionalidad
///
/// PATRÓN DE USO:
/// En Program.cs:
///     builder.Services.AddJwtAuthentication(builder.Configuration);
///     builder.Services.AddAuthorizationPolicies();
///     builder.Services.AddSwaggerWithJwt();
///
/// En lugar de tener 100+ líneas de configuración en Program.cs
/// </remarks>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configura autenticación JWT Bearer.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Lee configuración JwtSettings de appsettings.json
    /// 2. Valida que SecretKey, Issuer, Audience estén configurados
    /// 3. Registra esquema de autenticación JWT Bearer como esquema por defecto
    /// 4. Configura validación de tokens:
    ///    - ValidateIssuer: Verifica que el token fue emitido por nuestra API
    ///    - ValidateAudience: Verifica que el token es para nuestra API
    ///    - ValidateLifetime: Rechaza tokens expirados
    ///    - ValidateIssuerSigningKey: Verifica firma criptográfica del token
    ///    - ClockSkew = Zero: NO tolerar tokens expirados (por defecto tolera 5 minutos)
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    /// - Controllers con [Authorize]: Middleware valida token automáticamente
    /// - JwtTokenGenerator (Infrastructure): Genera tokens compatibles con esta config
    /// - ClaimsPrincipal: Disponible en HttpContext.User con claims del token
    ///
    /// SEGURIDAD:
    /// - Clave secreta DEBE tener mínimo 32 caracteres (256 bits)
    /// - Usar HMAC-SHA256 (SecurityAlgorithms.HmacSha256)
    /// - En producción: Guardar SecretKey en Azure Key Vault o variables de entorno
    /// </remarks>
    /// <param name="services">Colección de servicios</param>
    /// <param name="configuration">Configuración de la aplicación (appsettings.json)</param>
    /// <returns>IServiceCollection para encadenar llamadas</returns>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey no está configurada en appsettings.json");

        if (secretKey.Length < 32)
            throw new InvalidOperationException("JwtSettings:SecretKey debe tener al menos 32 caracteres para seguridad HMAC-SHA256");

        // Registrar esquema de autenticación
        services.AddAuthentication(options =>
        {
            // Esquemas por defecto para autenticación y desafío (401 Unauthorized)
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            // Configurar validación de tokens
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero // NO tolerar tokens expirados
            };

            // Eventos para logging y debugging (opcional)
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    // Loguear fallos de autenticación
                    Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    // Token validado correctamente
                    var userId = context.Principal?.FindFirst("userId")?.Value;
                    Console.WriteLine($"Token validated for user: {userId}");
                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }

    /// <summary>
    /// Configura políticas de autorización basadas en roles.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Crea políticas con nombres descriptivos
    /// 2. Cada política define qué roles tienen acceso
    /// 3. Controllers/endpoints usan [Authorize(Policy = "NombrePolítica")]
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    ///
    /// En Controllers:
    ///     [Authorize(Policy = "AdminOnly")]
    ///     Solo SuperAdmin puede ejecutar esto
    ///
    /// En JWT Token:
    ///     Claims incluye: ClaimTypes.Role = "SuperAdmin"
    ///     Policy verifica que el claim existe y coincide
    ///
    /// VENTAJAS VS [Authorize(Roles = "...")]:
    /// - Centralización: Cambiar roles en un solo lugar
    /// - Legibilidad: "AdminOnly" es más claro que "SuperAdmin,Administrador"
    /// - Flexibilidad: Puedes agregar lógica compleja (ej: rol + claim custom)
    ///
    /// ROLES DEFINIDOS (enum RolUser):
    /// - SuperAdmin: Acceso total al sistema
    /// - Administrador: Gestión de proyectos y usuarios
    /// - ProfesionalTecnico: Gestión de solicitudes técnicas
    /// - Cliente: Solo ver sus propios proyectos
    /// </remarks>
    /// <param name="services">Colección de servicios</param>
    /// <returns>IServiceCollection para encadenar llamadas</returns>
    public static IServiceCollection AddAuthorizationPolicies(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Solo SuperAdmin
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("SuperAdmin"));

            // SuperAdmin o Administrador
            options.AddPolicy("AdminOrManager", policy =>
                policy.RequireRole("SuperAdmin", "Administrador"));

            // SuperAdmin, Administrador o ProfesionalTecnico
            options.AddPolicy("StaffOnly", policy =>
                policy.RequireRole("SuperAdmin", "Administrador", "ProfesionalTecnico"));

            // Solo clientes (raramente usado)
            options.AddPolicy("ClientsOnly", policy =>
                policy.RequireRole("Cliente"));

            // Política personalizada: Usuario activo
            options.AddPolicy("ActiveUsersOnly", policy =>
                policy.RequireClaim("activo", "True"));
        });

        return services;
    }

    /// <summary>
    /// Configura CORS (Cross-Origin Resource Sharing) para permitir peticiones desde frontend.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Lee orígenes permitidos de appsettings.json
    /// 2. Crea política CORS con esos orígenes
    /// 3. Permite cualquier método HTTP (GET, POST, PUT, DELETE)
    /// 4. Permite cualquier header
    /// 5. Permite credenciales (cookies, JWT en headers)
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    ///
    /// En Program.cs:
    ///     app.UseCors("AllowSpecificOrigins"); // ANTES de UseAuthorization
    ///
    /// Frontend (Angular/React):
    ///     fetch('https://api.dconceptos.com/api/users', {
    ///         method: 'POST',
    ///         headers: { 'Authorization': 'Bearer ' + token },
    ///         credentials: 'include'
    ///     })
    ///
    /// SEGURIDAD:
    /// - Desarrollo: Permitir http://localhost:4200 (Angular dev server)
    /// - Producción: SOLO https://dconceptos.com (dominio real)
    /// - NUNCA usar AllowAnyOrigin() en producción (vulnerabilidad de seguridad)
    /// </remarks>
    /// <param name="services">Colección de servicios</param>
    /// <param name="configuration">Configuración de la aplicación</param>
    /// <returns>IServiceCollection para encadenar llamadas</returns>
    public static IServiceCollection AddCorsConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? new[] { "http://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy("AllowSpecificOrigins", builder =>
            {
                builder.WithOrigins(allowedOrigins)
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .AllowCredentials();
            });
        });

        return services;
    }

    /// <summary>
    /// Configura Swagger/OpenAPI con autenticación JWT integrada.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Configura generación de documentación OpenAPI (Swagger)
    /// 2. Agrega definición de seguridad JWT en Swagger UI
    /// 3. Permite probar endpoints autenticados desde Swagger
    /// 4. Usuarios pueden hacer clic en "Authorize" y pegar su JWT
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    ///
    /// En Swagger UI:
    ///     1. Click en botón "Authorize" (candado verde)
    ///     2. Ingresar: Bearer {tu_token_jwt}
    ///     3. Todos los requests subsecuentes incluyen el header:
    ///        Authorization: Bearer {token}
    ///
    /// Endpoints con [Authorize]:
    ///     Swagger muestra candado cerrado 🔒
    ///     Indica que requiere autenticación
    ///
    /// MEJORAS OPCIONALES:
    /// - Agregar XML comments para documentación de endpoints
    /// - Incluir ejemplos de request/response
    /// - Versionado de API (v1, v2)
    /// </remarks>
    /// <param name="services">Colección de servicios</param>
    /// <returns>IServiceCollection para encadenar llamadas</returns>
    public static IServiceCollection AddSwaggerWithJwt(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // Información de la API
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "DConceptos API",
                Version = "v1",
                Description = "API para gestión de proyectos de construcción DConceptos",
                Contact = new OpenApiContact
                {
                    Name = "Soporte DConceptos",
                    Email = "soporte@dconceptos.com"
                }
            });

            // Incluir comentarios XML para documentación
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Habilitar anotaciones de Swagger
            options.EnableAnnotations();

            // Configuración de seguridad JWT en Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Ingresa el token JWT en el formato: Bearer {token}\n\n" +
                              "Ejemplo: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
            });

            // Requerir JWT en todos los endpoints con [Authorize]
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Configura controladores con opciones personalizadas.
    /// </summary>
    /// <remarks>
    /// FUNCIONAMIENTO PASO A PASO:
    ///
    /// 1. Registra todos los controllers del assembly
    /// 2. Suprime validación automática de ModelState
    ///    (porque usamos FluentValidation con MediatR Pipeline Behavior)
    /// 3. Configura opciones de serialización JSON
    ///
    /// INTERACCIÓN CON EL RESTO DEL CÓDIGO:
    ///
    /// Pipeline de validación:
    ///     Controller recibe request
    ///     → NO valida aquí (SuppressModelStateInvalidFilter = true)
    ///     → MediatR envía command a handler
    ///     → ValidationBehavior ejecuta FluentValidation
    ///     → Si inválido: lanza ValidationException
    ///     → ExceptionHandlingMiddleware captura y retorna 400 Bad Request
    ///
    /// VENTAJAS:
    /// - Validación centralizada en Application Layer
    /// - Controllers delgados y desacoplados
    /// - Mensajes de error consistentes
    /// </remarks>
    /// <param name="services">Colección de servicios</param>
    /// <returns>IServiceCollection para encadenar llamadas</returns>
    public static IServiceCollection AddCustomControllers(
        this IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                // En .NET 9, suprimir la validación automática se hace solo con esta opción
                // Permite que FluentValidation en ValidationBehavior maneje toda la validación
                options.SuppressModelStateInvalidFilter = true;
                
                // Suprime mapeo automático de errores de cliente
                // Da control total sobre las respuestas de error
                options.SuppressMapClientErrors = true;
            });

        return services;
    }
}

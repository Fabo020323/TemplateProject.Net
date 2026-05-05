# 📘 ELEMENTOS FALTANTES EN LAS GUÍAS - MÓDULO USUARIO

> 🔍 **Documento de análisis**: Elementos implementados o necesarios que faltan en las guías Parte 1 y Parte 2

---

## ❌ ELEMENTOS FALTANTES

### 1. **Métodos Faltantes en la Entidad User**

Los handlers usan estos métodos pero NO están documentados en la guía:

#### `UpdateProfile()`

**Usado en:** UpdateUserCommandHandler  
**Falta en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
/// <summary>
/// Actualiza el perfil del usuario.
/// </summary>
public void UpdateProfile(string nombreCompleto, string? telefono, string? avatarUrl)
{
    if (string.IsNullOrWhiteSpace(nombreCompleto))
        throw new InvalidValueException("USER_NAME_EMPTY", "El nombre es requerido");

    if (nombreCompleto.Length < 3)
        throw new InvalidValueException("USER_NAME_TOO_SHORT", "El nombre debe tener al menos 3 caracteres");

    if (nombreCompleto.Length > 200)
        throw new InvalidValueException("USER_NAME_TOO_LONG", "El nombre no puede exceder 200 caracteres");

    NombreCompleto = nombreCompleto.Trim();
    Telefono = telefono?.Trim();
    AvatarUrl = avatarUrl?.Trim();

    UpdatedAt = DateTime.UtcNow;
}
```

---

#### `UpdatePassword()`

**Usado en:** ChangePasswordCommandHandler  
**Falta en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
/// <summary>
/// Actualiza la contraseña hasheada del usuario.
/// </summary>
public void UpdatePassword(string newPasswordHash)
{
    if (string.IsNullOrWhiteSpace(newPasswordHash))
        throw new InvalidValueException("USER_PASSWORD_HASH_EMPTY", "El hash de contraseña es requerido");

    PasswordHash = newPasswordHash;
    UpdatedAt = DateTime.UtcNow;

    // Publicar evento
    AddDomainEvent(new UserPasswordCambiadoEvent(Id, DateTime.UtcNow));
}
```

---

#### `SetTelefono()`

**Usado en:** CreateUserCommandHandler (mencionado pero no usado realmente)  
**Falta en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
/// <summary>
/// Establece o actualiza el teléfono del usuario.
/// </summary>
public void SetTelefono(string? telefono)
{
    if (telefono != null && telefono.Length > 20)
        throw new InvalidValueException("USER_PHONE_TOO_LONG", "El teléfono no puede exceder 20 caracteres");

    Telefono = telefono?.Trim();
    UpdatedAt = DateTime.UtcNow;
}
```

---

#### `RecordLastLogin()`

**Usado en:** AuthController  
**Falta en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
private DateTime? LastLoginAt { get; set; }  // Agregar propiedad

/// <summary>
/// Registra el último acceso del usuario.
/// </summary>
public void RecordLastLogin()
{
    LastLoginAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
}
```

---

#### `SetPasswordHash()` (usado en CreateUserCommandHandler)

**Alternativa:** Ya existe como parte del constructor, pero se menciona `SetPasswordHash()` en algunos ejemplos.

**Solución:** Cambiar en los ejemplos para usar directamente en el factory method `Crear()` o agregar:

```csharp
/// <summary>
/// Establece el hash de contraseña (solo para creación).
/// </summary>
internal void SetPasswordHash(string passwordHash)
{
    if (string.IsNullOrWhiteSpace(passwordHash))
        throw new InvalidValueException("USER_PASSWORD_HASH_EMPTY", "El hash es requerido");

    PasswordHash = passwordHash;
}
```

---

### 2. **PaginatedList.CreateAsync() - Método Faltante**

**Existe el archivo:** `Application/Common/Models/PaginatedList.cs`  
**Problema:** Falta el método estático `CreateAsync` usado en GetUsersQueryHandler

#### Implementación Completa de PaginatedList:

```csharp
namespace DConceptos_APK.Application.Common.Models;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// Lista paginada genérica para queries.
/// </summary>
public class PaginatedList<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }  // Corregir: era "TotalPage"
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PaginatedList(List<T> items, int totalCount, int pageNumber, int totalPages)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        TotalPages = totalPages;
    }

    /// <summary>
    /// Crea una lista paginada desde un IQueryable.
    /// </summary>
    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PaginatedList<T>(items, totalCount, pageNumber, totalPages);
    }
}
```

---

### 3. **Interfaces de Application Faltantes en la Guía**

Ya están implementadas en tu proyecto pero NO documentadas en las guías:

#### ICurrentUserService

**Archivo existe:** `Application/Common/Interfaces/ICurrentUserService.cs`  
**Falta documentar en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio para obtener información del usuario autenticado actual.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
```

**Implementación en Infrastructure:**

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return userId != null ? Guid.Parse(userId) : null;
        }
    }

    public string? Email => _httpContextAccessor.HttpContext?.User?
        .FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }
}
```

---

#### IDateTime

**Archivo existe:** `Application/Common/Interfaces/IDateTime.cs`  
**Falta documentar en:** ENTIDAD_USUARIO_GUIA_COMPLETA.md

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Abstracción del servicio de fecha/hora para testing.
/// </summary>
public interface IDateTime
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
```

**Implementación en Infrastructure:**

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
```

---

### 4. **ValidationException Personalizada**

**Usado en:** ValidationBehavior  
**Falta en:** Ambas guías

```csharp
namespace DConceptos_APK.Application.Common.Exceptions;

using FluentValidation.Results;

/// <summary>
/// Excepción lanzada cuando falla la validación de FluentValidation.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("Uno o más errores de validación ocurrieron.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key,
                         failureGroup => failureGroup.ToArray());
    }
}
```

---

### 5. **Configuración de Program.cs / Startup**

**Falta en:** Ambas guías

#### Program.cs Completo:

```csharp
using DConceptos_APK.Application;
using DConceptos_APK.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar capas de Clean Architecture
builder.Services.AddApplication();  // MediatR, FluentValidation, AutoMapper, Behaviors
builder.Services.AddInfrastructure(builder.Configuration);  // DbContext, Repositories, Services

// Configurar HttpContextAccessor para CurrentUserService
builder.Services.AddHttpContextAccessor();

// Configurar autenticación JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!))
        };
    });

// Configurar autorización
builder.Services.AddAuthorization();

// Configurar CORS (si es necesario)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();  // Debe ir ANTES de UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
```

---

#### Infrastructure/DependencyInjection.cs Completo:

```csharp
namespace DConceptos_APK.Infrastructure;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Infrastructure.Persistence;
using DConceptos_APK.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // Services
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IDateTime, DateTimeService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
```

---

### 6. **Middleware de Manejo de Errores Global**

**Falta en:** Ambas guías

```csharp
namespace DConceptos_APK.WebApi.Middleware;

using DConceptos_APK.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

/// <summary>
/// Middleware global para capturar y formatear excepciones.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió una excepción no controlada");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ValidationException validationException => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                message = "Errores de validación",
                errors = validationException.Errors
            },
            _ => new
            {
                statusCode = (int)HttpStatusCode.InternalServerError,
                message = "Ocurrió un error interno en el servidor",
                details = exception.Message
            }
        };

        context.Response.StatusCode = response.statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}

// Extension method
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
```

**Usar en Program.cs:**

```csharp
app.UseExceptionHandlingMiddleware();  // Agregar al inicio del pipeline
```

---

## 📊 RESUMEN DE ELEMENTOS FALTANTES

| Categoría         | Elemento                    | Estado              | Dónde Agregar               |
| ----------------- | --------------------------- | ------------------- | --------------------------- |
| **Métodos User**  | UpdateProfile()             | ❌ Falta            | Parte 1 - Entidad User      |
| **Métodos User**  | UpdatePassword()            | ❌ Falta            | Parte 1 - Entidad User      |
| **Métodos User**  | SetTelefono()               | ❌ Falta            | Parte 1 - Entidad User      |
| **Métodos User**  | RecordLastLogin()           | ❌ Falta            | Parte 1 - Entidad User      |
| **PaginatedList** | CreateAsync()               | ❌ Falta            | Parte 2 - Common/Models     |
| **Interfaces**    | ICurrentUserService         | ❌ Falta documentar | Parte 1 - Application Layer |
| **Interfaces**    | IDateTime                   | ❌ Falta documentar | Parte 1 - Application Layer |
| **Services**      | CurrentUserService          | ❌ Falta            | Parte 1 - Infrastructure    |
| **Services**      | DateTimeService             | ❌ Falta            | Parte 1 - Infrastructure    |
| **Exceptions**    | ValidationException         | ❌ Falta            | Parte 2 - Common/Exceptions |
| **Config**        | Program.cs completo         | ❌ Falta            | Parte 2 - Startup/Config    |
| **Config**        | Infrastructure DI           | ❌ Falta completo   | Parte 1 - Infrastructure    |
| **Middleware**    | ExceptionHandlingMiddleware | ❌ Falta            | Parte 2 - Middleware        |

---

## ✅ SOLUCIÓN

Necesito crear **PARTE 3** con:

1. Métodos faltantes de User
2. Servicios de Infrastructure (CurrentUserService, DateTimeService)
3. Configuración completa (Program.cs, DI)
4. Middleware de manejo de errores
5. Corrección de PaginatedList

¿Quieres que cree la **Parte 3** con todos estos elementos faltantes?

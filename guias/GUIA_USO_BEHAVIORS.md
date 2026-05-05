# 📋 GUÍA DE USO - MediatR Behaviors

## 🎯 Behaviors Implementados

Tienes **5 behaviors** implementados que se ejecutan en el pipeline de MediatR:

### 1. **ValidationBehavior** ✅

- **Propósito:** Valida automáticamente todos los Commands/Queries con FluentValidation
- **Cuándo se ejecuta:** ANTES del Handler
- **Qué hace:** Lanza `ValidationException` si hay errores de validación

### 2. **LoggingBehavior** ✅

- **Propósito:** Registra qué Commands/Queries se ejecutan y cuánto tardan
- **Cuándo se ejecuta:** ANTES y DESPUÉS del Handler
- **Qué hace:** Logs con `ILogger` (inicio, fin con tiempo, o error)

### 3. **PerformanceBehavior** ✅

- **Propósito:** Registra advertencia si una operación tarda más de 500ms
- **Cuándo se ejecuta:** Envuelve al Handler
- **Qué hace:** Log warning si supera el umbral de tiempo

### 4. **TransactionBehavior** ✅ NUEVO

- **Propósito:** Envuelve Commands en transacciones de BD (ACID)
- **Cuándo se ejecuta:** Solo en Commands (no Queries)
- **Qué hace:** BEGIN TRANSACTION → Handler → COMMIT o ROLLBACK

### 5. **CachingBehavior** ✅ NUEVO

- **Propósito:** Cachea resultados de Queries para mejorar rendimiento
- **Cuándo se ejecuta:** Solo en Queries marcadas con `ICacheableQuery`
- **Qué hace:** Busca en caché → Si no hay, ejecuta query y cachea

---

## 📊 Orden de Ejecución del Pipeline

```
Controller
   │
   ├─ _mediator.Send(command/query)
   │
   ▼
┌─────────────────────────────────────────────────┐
│  MEDIATR PIPELINE                               │
├─────────────────────────────────────────────────┤
│                                                  │
│  1️⃣ LoggingBehavior                            │
│     └─ Log: "Iniciando CreateUserCommand"      │
│                                                  │
│  2️⃣ ValidationBehavior                         │
│     └─ Valida con FluentValidation             │
│     └─ Si falla: throw ValidationException     │
│                                                  │
│  3️⃣ PerformanceBehavior                        │
│     └─ Inicia cronómetro                       │
│                                                  │
│  4️⃣ CachingBehavior (solo Queries cacheable)   │
│     └─ Busca en caché primero                  │
│                                                  │
│  5️⃣ TransactionBehavior (solo Commands)        │
│     └─ BEGIN TRANSACTION                       │
│                                                  │
│  ⭐ HANDLER (tu código)                         │
│     └─ Ejecuta lógica de negocio               │
│                                                  │
│  5️⃣ TransactionBehavior                        │
│     └─ COMMIT o ROLLBACK                       │
│                                                  │
│  4️⃣ CachingBehavior                            │
│     └─ Guarda resultado en caché               │
│                                                  │
│  3️⃣ PerformanceBehavior                        │
│     └─ Si > 500ms: Log warning                 │
│                                                  │
│  1️⃣ LoggingBehavior                            │
│     └─ Log: "Completado en 234ms"              │
│                                                  │
└─────────────────────────────────────────────────┘
   │
   ▼
Controller recibe Result<T>
```

---

## ⚙️ Configuración en DependencyInjection.cs

### Application Layer

**Ubicación:** `src/DConceptos_APK.Application/DependencyInjection.cs`

```csharp
using System.Reflection;
using DConceptos_APK.Application.Common.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DConceptos_APK.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 1. Registrar MediatR
        services.AddMediatR(config =>
        {
            // Registrar todos los handlers del assembly
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // Registrar Behaviors en ORDEN ESPECÍFICO:
            // El orden importa: se ejecutan de arriba hacia abajo (ida)
            // y de abajo hacia arriba (vuelta)

            // PRIMERO: Logging (para registrar todo)
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));

            // SEGUNDO: Validation (valida antes de procesar)
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));

            // TERCERO: Performance (mide tiempo total)
            config.AddOpenBehavior(typeof(PerformanceBehavior<,>));

            // CUARTO: Caching (solo Queries con ICacheableQuery)
            config.AddOpenBehavior(typeof(CachingBehavior<,>));

            // QUINTO: Transaction (solo Commands)
            config.AddOpenBehavior(typeof(TransactionBehavior<,>));
        });

        // 2. Registrar FluentValidation validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 3. Registrar AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // 4. Registrar Distributed Cache (para CachingBehavior)
        // Opción A: In-Memory Cache (desarrollo)
        services.AddDistributedMemoryCache();

        // Opción B: Redis Cache (producción) - comentado
        // services.AddStackExchangeRedisCache(options =>
        // {
        //     options.Configuration = configuration["Redis:ConnectionString"];
        //     options.InstanceName = "DConceptos_";
        // });

        return services;
    }
}
```

---

## 📝 Ejemplos de Uso

### 1. Command Normal (usa todos los behaviors)

```csharp
// Command
public record CreateUserCommand(
    string NombreCompleto,
    string Email,
    string Password,
    RolUser Rol) : IRequest<Result<Guid>>;

// Handler
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService;

    public async Task<Result<Guid>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        // 1. LoggingBehavior registró inicio
        // 2. ValidationBehavior ya validó
        // 3. TransactionBehavior inició transacción

        // Tu código aquí:
        var email = Email.Create(request.Email);
        var passwordHash = _passwordService.HashPassword(request.Password);
        var user = User.Create(request.NombreCompleto, email, passwordHash, request.Rol);

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. TransactionBehavior hará COMMIT
        // 5. PerformanceBehavior registrará si tardó > 500ms
        // 6. LoggingBehavior registrará tiempo total

        return Result<Guid>.Success(user.Id);
    }
}

// Validator (ejecutado por ValidationBehavior)
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(200);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(254);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6);
    }
}
```

---

### 2. Query Normal (sin caché)

```csharp
// Query
public record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDto>>;

// Handler
public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public async Task<Result<UserDto>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        // 1. LoggingBehavior registró inicio
        // 2. NO ValidationBehavior (queries simples no necesitan)
        // 3. NO TransactionBehavior (es Query, no Command)
        // 4. NO CachingBehavior (no implementa ICacheableQuery)

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
            return Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

        var dto = _mapper.Map<UserDto>(user);

        // 5. PerformanceBehavior registrará si tardó > 500ms
        // 6. LoggingBehavior registrará tiempo

        return Result<UserDto>.Success(dto);
    }
}
```

---

### 3. Query con Caché (RÁPIDA)

```csharp
// Query implementa ICacheableQuery
public record GetUserByIdQuery(Guid UserId)
    : IRequest<Result<UserDto>>, ICacheableQuery;  // ← Marca como cacheable
    //                            ↑
    //                   CachingBehavior se activará

// Handler (IGUAL que sin caché)
public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    // Código idéntico al ejemplo anterior
    // CachingBehavior se encarga automáticamente:
    // - Primera llamada: Ejecuta handler y guarda en caché
    // - Siguientes llamadas: Retorna desde caché (ultra rápido)
}

// Uso:
var query = new GetUserByIdQuery(userId);
var result = await _mediator.Send(query);

// Primera vez:  ~50-200ms (consulta BD + guarda en caché)
// Segunda vez:  ~1-5ms (desde caché) ⚡
// ...expira en 5 minutos o cuando cambies el usuario
```

---

## 🔥 PerformanceBehavior - ¿Qué Hace?

**PerformanceBehavior** NO es lo mismo que TransactionBehavior.

### Diferencias:

| Aspecto            | PerformanceBehavior            | TransactionBehavior            |
| ------------------ | ------------------------------ | ------------------------------ |
| **Propósito**      | Monitorear tiempo de ejecución | Garantizar atomicidad (ACID)   |
| **Qué hace**       | Log warning si tarda > 500ms   | BEGIN → COMMIT o ROLLBACK      |
| **Cuándo actúa**   | Siempre (Commands y Queries)   | Solo Commands                  |
| **Modifica datos** | No, solo registra logs         | Sí, maneja transacciones de BD |
| **Para qué sirve** | Detectar operaciones lentas    | Asegurar consistencia de datos |

### Ejemplo de PerformanceBehavior en acción:

```csharp
// Escenario 1: Operación RÁPIDA (< 500ms)
var result = await _mediator.Send(new GetUserByIdQuery(userId));

// Log de LoggingBehavior:
// [INFO] Iniciando GetUserByIdQuery
// [INFO] Completado GetUserByIdQuery en 120ms

// PerformanceBehavior NO registra nada (< 500ms)


// Escenario 2: Operación LENTA (> 500ms)
var result = await _mediator.Send(new GetComplexReportQuery());

// Log de LoggingBehavior:
// [INFO] Iniciando GetComplexReportQuery
// [INFO] Completado GetComplexReportQuery en 1234ms

// PerformanceBehavior SÍ registra:
// [WARNING] ⚠️ Long Running Request: GetComplexReportQuery (1234ms) {...}
//           ↑
//      Te alerta que esta operación es lenta y debe optimizarse
```

**Ventajas:**

- Detecta cuellos de botella automáticamente
- No necesitas agregar logs manualmente en cada handler
- Útil para optimización y debugging

---

## 🎓 Resumen

| Behavior                | Cuándo se usa                  | Qué hace                          |
| ----------------------- | ------------------------------ | --------------------------------- |
| **LoggingBehavior**     | Siempre                        | Registra inicio/fin con tiempo    |
| **ValidationBehavior**  | Commands/Queries con Validator | Valida input con FluentValidation |
| **PerformanceBehavior** | Siempre                        | Alerta si tarda > 500ms           |
| **CachingBehavior**     | Queries con `ICacheableQuery`  | Cachea resultados                 |
| **TransactionBehavior** | Solo Commands                  | Envuelve en transacción DB        |

**Siguiente paso:** Registrar estos behaviors en `DependencyInjection.cs` como se muestra arriba.

---

## 📦 Paquetes NuGet Requeridos

```xml
<!-- En DConceptos_APK.Application.csproj -->
<PackageReference Include="MediatR" Version="12.2.0" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.0" />
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
<PackageReference Include="Microsoft.Extensions.Caching.Abstractions" Version="8.0.0" />

<!-- Para CachingBehavior - Opción A: In-Memory (desarrollo) -->
<PackageReference Include="Microsoft.Extensions.Caching.Memory" Version="8.0.0" />

<!-- Para CachingBehavior - Opción B: Redis (producción) -->
<!-- <PackageReference Include="Microsoft.Extensions.Caching.StackExchangeRedis" Version="8.0.0" /> -->
```

¡Todos los behaviors están listos para usar! 🎉

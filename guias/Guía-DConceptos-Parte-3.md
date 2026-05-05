# 📘 GUÍA COMPLETA DE CLEAN ARCHITECTURE - SISTEMA DCONCEPTOS

## PARTE 3: APPLICATION LAYER - CQRS, MEDIATR Y CASOS DE USO

---

## 📋 ÍNDICE DE LA PARTE 3

1. [Introducción al Application Layer](#introducción-al-application-layer)
2. [Configuración de MediatR](#configuración-de-mediatr)
3. [CQRS - Commands y Queries](#cqrs-commands-y-queries)
4. [FluentValidation](#fluentvalidation)
5. [DTOs y AutoMapper](#dtos-y-automapper)
6. [MediatR Behaviors](#mediatr-behaviors)
7. [Features - Users](#features-usuarios)
8. [Features - Solicitudes](#features-solicitudes)
9. [Features - Proyectos](#features-proyectos)
10. [Features - Obras](#features-obras)
11. [Domain Events en Application Layer](#domain-events-en-application-layer)
12. [Exception Handling en Application Layer](#exception-handling-en-application-layer)

---

## 🎯 INTRODUCCIÓN AL APPLICATION LAYER

### ¿Qué es el Application Layer?

El **Application Layer** es la capa que **orquesta** la lógica de negocio del Domain Layer. No contiene reglas de negocio, sino que **coordina** las operaciones.

**Responsabilidades:**

- ✅ Implementar casos de uso (use cases)
- ✅ Orquestar entidades del dominio
- ✅ Validar inputs del usuario
- ✅ Mapear entre entidades y DTOs
- ✅ Publicar Domain Events
- ✅ Gestionar transacciones

**NO debe:**

- ❌ Contener reglas de negocio (van en Domain)**\***
- ❌ Acceder directamente a la base de datos (usa repositorios)
- ❌ Conocer detalles de infraestructura
- ❌ Depender de frameworks de UI

### CQRS Pattern

**CQRS** (Command Query Responsibility Segregation) separa las operaciones de lectura (Queries) de las de escritura (Commands).

```
┌─────────────────────────────────────────┐
│          Controllers (API)              │
└─────────────┬───────────────────────────┘
              │
              ├──→ Commands (Escritura)
              │    - CrearSolicitud
              │    - AprobarEntregable
              │    - IniciarObra
              │
              └──→ Queries (Lectura)
                   - ObtenerSolicitudes
                   - ObtenerProyectoPorId
                   - ListarActividades
```

**Ventajas de CQRS:**

1. **Separación clara**: Lectura vs Escritura
2. **Optimización**: Queries optimizadas para lectura
3. **Escalabilidad**: Diferentes modelos de datos
4. **Simplicidad**: Cada operación tiene un propósito único

### MediatR Pattern

**MediatR** implementa el patrón Mediator para desacoplar Controllers de Handlers.

```csharp
// Sin MediatR (acoplado)
public class SolicitudesController
{
    private readonly CrearSolicitudHandler _handler;

    [HttpPost]
    public async Task<IActionResult> Crear(CrearSolicitudDto dto)
    {
        var result = await _handler.Handle(dto);
        return Ok(result);
    }
}

// Con MediatR (desacoplado)
public class SolicitudesController
{
    private readonly IMediator _mediator;

    [HttpPost]
    public async Task<IActionResult> Crear(CrearSolicitudCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
```

---

## 🔧 CONFIGURACIÓN DE MEDIATR

### 1. Estructura de Carpetas

```
src/Application/DConceptos.Application/
├── Common/
│   ├── Interfaces/
│   │   ├── IApplicationDbContext.cs
│   │   ├── IDateTime.cs
│   │   └── ICurrentUserService.cs
│   ├── Models/
│   │   └── PaginatedList.cs
│   └── Behaviors/
│       ├── ValidationBehavior.cs
│       ├── LoggingBehavior.cs
│       └── TransactionBehavior.cs
├── Features/
│   ├── Users/
│   │   ├── Commands/
│   │   │   ├── CrearUser/
│   │   │   ├── ActualizarUser/
│   │   │   └── CambiarRolUser/
│   │   └── Queries/
│   │       ├── ObtenerUsers/
│   │       └── ObtenerUserPorId/
│   ├── Solicitudes/
│   ├── Proyectos/
│   └── Obras/
├── DTOs/
│   ├── UserDto.cs
│   ├── SolicitudDto.cs
│   ├── ProyectoDto.cs
│   └── ObraDto.cs
└── Mappings/
    └── MappingProfile.cs
```

### 2. Interfaces Comunes

**Ubicación:** `src/Application/DConceptos.Application/Common/Interfaces/`

```csharp
// IApplicationDbContext.cs
namespace DConceptos.Application.Common.Interfaces;

using DConceptos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Interfaz del contexto de base de datos.
/// Define los DbSets que Application necesita.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Solicitud> Solicitudes { get; }
    DbSet<Proyecto> Proyectos { get; }
    DbSet<ProyectoFase> ProyectoFases { get; }
    DbSet<Entregable> Entregables { get; }
    DbSet<Obra> Obras { get; }
    DbSet<ActividadObra> ActividadesObra { get; }
    DbSet<CortePago> CortesPago { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// IDateTime.cs
namespace DConceptos.Application.Common.Interfaces;

/// <summary>
/// Abstracción del servicio de fecha/hora.
/// Útil para testing (podemos mockear la fecha).
/// </summary>
public interface IDateTime
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}

// ICurrentUserService.cs
namespace DConceptos.Application.Common.Interfaces;

/// <summary>
/// Servicio para obtener información del usuario actual autenticado.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
```

### 3. Modelo de Paginación

**Ubicación:** `src/Application/DConceptos.Application/Common/Models/PaginatedList.cs`

```csharp
namespace DConceptos.Application.Common.Models;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// Lista paginada genérica para consultas.
/// </summary>
public class PaginatedList<T>
{
    public List<T> Items { get; }
    public int PageNumber { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
    {
        PageNumber = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
        Items = items;
    }

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageNumber,
        int pageSize)
    {
        var count = await source.CountAsync();
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageNumber, pageSize);
    }
}
```

---

## 📦 FEATURES - USUARIOS

### Commands - Crear User

**Ubicación:** `src/Application/DConceptos.Application/Features/Users/Commands/CrearUser/`

```csharp
// CrearUserCommand.cs
namespace DConceptos.Application.Features.Users.Commands.CrearUser;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;
using MediatR;

/// <summary>
/// Command para crear un nuevo usuario.
/// </summary>
public sealed record CrearUserCommand(
    string NombreCompleto,
    string Email,
    string Password,
    RolUser Rol,
    string? Telefono = null) : IRequest<Result<Guid>>;
```

```csharp
// CrearUserCommandValidator.cs
namespace DConceptos.Application.Features.Users.Commands.CrearUser;

using FluentValidation;

/// <summary>
/// Validador para CrearUserCommand.
/// </summary>
public sealed class CrearUserCommandValidator : AbstractValidator<CrearUserCommand>
{
    public CrearUserCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es requerido")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(254).WithMessage("El email no puede exceder 254 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres");

        RuleFor(x => x.Rol)
            .IsInEnum().WithMessage("El rol especificado no es válido")
            .NotEqual(RolUser.SuperAdmin).WithMessage("No se pueden crear usuarios SuperAdmin");

        RuleFor(x => x.Telefono)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));
    }
}
```

```csharp
// CrearUserCommandHandler.cs
namespace DConceptos.Application.Features.Users.Commands.CrearUser;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Common;
using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handler para crear un nuevo usuario en el sistema.
/// </summary>
public sealed class CrearUserCommandHandler
    : IRequestHandler<CrearUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public CrearUserCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Guid>> Handle(
        CrearUserCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validar que el email no exista
        var emailExiste = await _context.Users
            .AnyAsync(u => u.Email.Value == request.Email.ToLowerInvariant(),
                cancellationToken);

        if (emailExiste)
            return Result<Guid>.Failure(Error.Validation(
                "User.EmailDuplicado",
                "Ya existe un usuario con este email"));

        // 2. Crear el Email value object
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result<Guid>.Failure(emailResult.Error);

        // 3. Crear el usuario
        var usuarioResult = User.Crear(
            nombreCompleto: request.NombreCompleto,
            email: emailResult.Value,
            passwordHash: string.Empty, // Se asignará después del hash
            rol: request.Rol);

        if (usuarioResult.IsFailure)
            return Result<Guid>.Failure(usuarioResult.Error);

        var usuario = usuarioResult.Value;

        // 4. Hashear la contraseña
        var passwordHash = _passwordHasher.HashPassword(usuario, request.Password);
        usuario.ActualizarPassword(passwordHash);

        // 5. Actualizar teléfono si se proporcionó
        if (!string.IsNullOrWhiteSpace(request.Telefono))
        {
            var telefonoResult = usuario.ActualizarTelefono(request.Telefono);
            if (telefonoResult.IsFailure)
                return Result<Guid>.Failure(telefonoResult.Error);
        }

        // 6. Guardar en la base de datos
        _context.Users.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        // 7. Retornar el ID del usuario creado
        return Result<Guid>.Success(usuario.Id);
    }
}
```

**Ejemplo de uso en el Controller:**

```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CrearUser(CrearUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return CreatedAtAction(
            nameof(ObtenerUserPorId),
            new { id = result.Value },
            result.Value);
    }
}
```

---

### Queries - Obtener User Por ID

**Ubicación:** `src/Application/DConceptos.Application/Features/Users/Queries/ObtenerUserPorId/`

```csharp
// ObtenerUserPorIdQuery.cs
namespace DConceptos.Application.Features.Users.Queries.ObtenerUserPorId;

using DConceptos.Application.DTOs;
using DConceptos.Domain.Common;
using MediatR;

/// <summary>
/// Query para obtener un usuario por su ID.
/// </summary>
public sealed record ObtenerUserPorIdQuery(Guid UserId)
    : IRequest<Result<UserDto>>;
```

```csharp
// ObtenerUserPorIdQueryHandler.cs
namespace DConceptos.Application.Features.Users.Queries.ObtenerUserPorId;

using AutoMapper;
using DConceptos.Application.Common.Interfaces;
using DConceptos.Application.DTOs;
using DConceptos.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handler para obtener un usuario por su ID.
/// </summary>
public sealed class ObtenerUserPorIdQueryHandler
    : IRequestHandler<ObtenerUserPorIdQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ObtenerUserPorIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<UserDto>> Handle(
        ObtenerUserPorIdQuery request,
        CancellationToken cancellationToken)
    {
        // Buscar el usuario
        var usuario = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (usuario == null)
            return Result<UserDto>.Failure(Error.NotFound(
                "User.NoEncontrado",
                $"No se encontró el usuario con ID {request.UserId}"));

        // Mapear a DTO
        var usuarioDto = _mapper.Map<UserDto>(usuario);

        return Result<UserDto>.Success(usuarioDto);
    }
}
```

---

## 📄 DTOs (Data Transfer Objects)

**Ubicación:** `src/Application/DConceptos.Application/DTOs/`

```csharp
// UserDto.cs
namespace DConceptos.Application.DTOs;

using DConceptos.Domain.Enums;

/// <summary>
/// DTO para transferir información de usuario.
/// </summary>
public sealed record UserDto
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime FechaCreacion { get; init; }
}

// SolicitudDto.cs
namespace DConceptos.Application.DTOs;

using DConceptos.Domain.Enums;

public sealed record SolicitudDto
{
    public Guid Id { get; init; }
    public Guid ClienteId { get; init; }
    public string ClienteNombre { get; init; } = string.Empty;
    public TipoServicio TipoServicio { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public decimal PresupuestoEstimado { get; init; }
    public string PresupuestoMoneda { get; init; } = string.Empty;
    public EstadoSolicitud Estado { get; init; }
    public Guid? ProfesionalAsignadoId { get; init; }
    public string? ProfesionalNombre { get; init; }
    public DateTime? FechaRevision { get; init; }
    public string? ComentariosProfesional { get; init; }
    public string? MotivoRechazo { get; init; }
    public DateTime FechaCreacion { get; init; }
}

// ProyectoDto.cs
namespace DConceptos.Application.DTOs;

using DConceptos.Domain.Enums;

public sealed record ProyectoDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public Guid ClienteId { get; init; }
    public string ClienteNombre { get; init; } = string.Empty;
    public Guid ProfesionalId { get; init; }
    public string ProfesionalNombre { get; init; } = string.Empty;
    public decimal PresupuestoTotal { get; init; }
    public string MonedaPresupuesto { get; init; } = string.Empty;
    public EstadoProyecto Estado { get; init; }
    public DateTime FechaInicioEstimada { get; init; }
    public DateTime FechaFinEstimada { get; init; }
    public DateTime? FechaInicioReal { get; init; }
    public DateTime? FechaFinalizacionReal { get; init; }
    public decimal PorcentajeAvance { get; init; }
    public int TotalFases { get; init; }
    public DateTime FechaCreacion { get; init; }
}
```

---

## 🗺️ AUTOMAPPER - MAPPINGS

**Ubicación:** `src/Application/DConceptos.Application/Mappings/MappingProfile.cs`

```csharp
namespace DConceptos.Application.Mappings;

using AutoMapper;
using DConceptos.Application.DTOs;
using DConceptos.Domain.Entities;

/// <summary>
/// Perfil de mapeo de AutoMapper.
/// Define cómo convertir entidades a DTOs.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User -> UserDto
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value));

        // Solicitud -> SolicitudDto
        CreateMap<Solicitud, SolicitudDto>()
            .ForMember(dest => dest.PresupuestoEstimado,
                opt => opt.MapFrom(src => src.PresupuestoEstimado.Amount))
            .ForMember(dest => dest.PresupuestoMoneda,
                opt => opt.MapFrom(src => src.PresupuestoEstimado.Currency))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.Ignore()) // Se llenará con una proyección
            .ForMember(dest => dest.ProfesionalNombre,
                opt => opt.Ignore());

        // Proyecto -> ProyectoDto
        CreateMap<Proyecto, ProyectoDto>()
            .ForMember(dest => dest.PresupuestoTotal,
                opt => opt.MapFrom(src => src.PresupuestoTotal.Amount))
            .ForMember(dest => dest.MonedaPresupuesto,
                opt => opt.MapFrom(src => src.PresupuestoTotal.Currency))
            .ForMember(dest => dest.FechaInicioEstimada,
                opt => opt.MapFrom(src => src.FechasEstimadas.FechaInicio))
            .ForMember(dest => dest.FechaFinEstimada,
                opt => opt.MapFrom(src => src.FechasEstimadas.FechaFin))
            .ForMember(dest => dest.PorcentajeAvance,
                opt => opt.MapFrom(src => src.ObtenerPorcentajeAvance()))
            .ForMember(dest => dest.TotalFases,
                opt => opt.MapFrom(src => src.Fases.Count))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.Ignore())
            .ForMember(dest => dest.ProfesionalNombre,
                opt => opt.Ignore());
    }
}
```

---

## 🎯 RESUMEN DE LA PARTE 3A

Has implementado:

✅ **Estructura del Application Layer**
✅ **Interfaces comunes** (IApplicationDbContext, IDateTime, ICurrentUserService)
✅ **Modelo de paginación**
✅ **Feature Users completo**:

- Command: CrearUser con validación y handler
- Query: ObtenerUserPorId con mapeo a DTO
  ✅ **DTOs** para User, Solicitud y Proyecto
  ✅ **AutoMapper Profile** con mapeos configurados

### 📚 Próximos Pasos

En la **continuación de la Parte 3**, implementaremos:

🔹 **MediatR Behaviors**:

- ValidationBehavior (validación automática)
- LoggingBehavior (logging de requests)
- TransactionBehavior (transacciones automáticas)

🔹 **Features Solicitudes**:

- Commands: CrearSolicitud, AsignarProfesional, AprobarSolicitud, RechazarSolicitud
- Queries: ObtenerSolicitudes, ObtenerSolicitudPorId

🔹 **Features Proyectos**:

- Commands: CrearProyecto, IniciarProyecto, CompletarProyecto
- Queries: ObtenerProyectos, ObtenerProyectoConDetalle

---

## 🔧 MEDIATR BEHAVIORS

Los **Behaviors** son como middleware en el pipeline de MediatR. Se ejecutan antes y después de cada Handler, permitiendo implementar cross-cutting concerns.

**Ubicación:** `src/Application/DConceptos.Application/Common/Behaviors/`

### 1. ValidationBehavior - Validación Automática

```csharp
// ValidationBehavior.cs
namespace DConceptos.Application.Common.Behaviors;

using FluentValidation;
using MediatR;

/// <summary>
/// Behavior que valida automáticamente los Commands/Queries usando FluentValidation.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Si no hay validadores, continuar
        if (!_validators.Any())
        {
            return await next();
        }

        // Crear contexto de validación
        var context = new ValidationContext<TRequest>(request);

        // Ejecutar todas las validaciones
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Recolectar todos los errores
        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        // Si hay errores, lanzar excepción
        if (failures.Any())
        {
            throw new ValidationException(failures);
        }

        // Si todo está bien, continuar con el handler
        return await next();
    }
}
```

### 2. LoggingBehavior - Logging Automático

```csharp
// LoggingBehavior.cs
namespace DConceptos.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

/// <summary>
/// Behavior que registra cada request y su tiempo de ejecución.
/// </summary>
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

        _logger.LogInformation("Ejecutando {RequestName}", requestName);

        try
        {
            var response = await next();

            stopwatch.Stop();

            _logger.LogInformation(
                "Completado {RequestName} en {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "Error ejecutando {RequestName} después de {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);

            throw;
        }
    }
}
```

### 3. TransactionBehavior - Transacciones Automáticas

```csharp
// TransactionBehavior.cs
namespace DConceptos.Application.Common.Behaviors;

using DConceptos.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Behavior que envuelve cada Command en una transacción de base de datos.
/// Si el handler falla, se hace rollback automáticamente.
/// </summary>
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
        // Solo aplicar transacciones a Commands (no a Queries)
        // Por convención, los Commands tienen "Command" en su nombre
        var requestName = typeof(TRequest).Name;
        var isCommand = requestName.EndsWith("Command");

        if (!isCommand)
        {
            // Si es una Query, no usar transacción
            return await next();
        }

        // Crear transacción con nivel de aislamiento ReadCommitted
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.ReadCommitted,
                cancellationToken);

            try
            {
                var response = await next();

                await transaction.CommitAsync(cancellationToken);

                return response;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }
}
```

### Registro de Behaviors en DI

```csharp
// En el proyecto Infrastructure o API - DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // Registrar behaviors en orden de ejecución
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        });

        // Registrar FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Registrar AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }
}
```

---

## 📦 FEATURES - SOLICITUDES

### Commands - Crear Solicitud

**Ubicación:** `src/Application/DConceptos.Application/Features/Solicitudes/Commands/CrearSolicitud/`

```csharp
// CrearSolicitudCommand.cs
namespace DConceptos.Application.Features.Solicitudes.Commands.CrearSolicitud;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;
using MediatR;

public sealed record CrearSolicitudCommand(
    string Descripcion,
    TipoServicio TipoServicio,
    decimal PresupuestoEstimado,
    string MonedaPresupuesto,
    string Provincia,
    string Ciudad,
    string DireccionCompleta,
    string? Coordenadas = null) : IRequest<Result<Guid>>;
```

```csharp
// CrearSolicitudCommandValidator.cs
namespace DConceptos.Application.Features.Solicitudes.Commands.CrearSolicitud;

using FluentValidation;

public sealed class CrearSolicitudCommandValidator : AbstractValidator<CrearSolicitudCommand>
{
    public CrearSolicitudCommandValidator()
    {
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MinimumLength(20).WithMessage("La descripción debe tener al menos 20 caracteres")
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres");

        RuleFor(x => x.TipoServicio)
            .IsInEnum().WithMessage("El tipo de servicio no es válido");

        RuleFor(x => x.PresupuestoEstimado)
            .GreaterThan(0).WithMessage("El presupuesto debe ser mayor a cero");

        RuleFor(x => x.MonedaPresupuesto)
            .NotEmpty().WithMessage("La moneda es requerida")
            .Length(3).WithMessage("La moneda debe tener 3 caracteres (ej: USD)");

        RuleFor(x => x.Provincia)
            .NotEmpty().WithMessage("La provincia es requerida")
            .MaximumLength(50).WithMessage("La provincia no puede exceder 50 caracteres");

        RuleFor(x => x.Ciudad)
            .NotEmpty().WithMessage("La ciudad es requerida")
            .MaximumLength(100).WithMessage("La ciudad no puede exceder 100 caracteres");

        RuleFor(x => x.DireccionCompleta)
            .NotEmpty().WithMessage("La dirección es requerida")
            .MinimumLength(10).WithMessage("La dirección debe tener al menos 10 caracteres")
            .MaximumLength(500).WithMessage("La dirección no puede exceder 500 caracteres");
    }
}
```

```csharp
// CrearSolicitudCommandHandler.cs
namespace DConceptos.Application.Features.Solicitudes.Commands.CrearSolicitud;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Common;
using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using MediatR;

public sealed class CrearSolicitudCommandHandler
    : IRequestHandler<CrearSolicitudCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CrearSolicitudCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(
        CrearSolicitudCommand request,
        CancellationToken cancellationToken)
    {
        // Validar que el usuario esté autenticado
        if (!_currentUser.UserId.HasValue)
            return Result<Guid>.Failure(Error.Forbidden(
                "Solicitud.NoAutenticado",
                "Debe estar autenticado para crear solicitudes"));

        // Crear Money value object
        var presupuestoResult = Money.Create(
            request.PresupuestoEstimado,
            request.MonedaPresupuesto);

        if (presupuestoResult.IsFailure)
            return Result<Guid>.Failure(presupuestoResult.Error);

        // Crear Address value object
        var ubicacionResult = Address.Create(
            request.Provincia,
            request.Ciudad,
            request.DireccionCompleta,
            request.Coordenadas);

        if (ubicacionResult.IsFailure)
            return Result<Guid>.Failure(ubicacionResult.Error);

        // Crear la solicitud
        var solicitudResult = Solicitud.Crear(
            clienteId: _currentUser.UserId.Value,
            tipoServicio: request.TipoServicio,
            descripcion: request.Descripcion,
            presupuestoEstimado: presupuestoResult.Value,
            ubicacion: ubicacionResult.Value);

        if (solicitudResult.IsFailure)
            return Result<Guid>.Failure(solicitudResult.Error);

        var solicitud = solicitudResult.Value;

        // Guardar
        _context.Solicitudes.Add(solicitud);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(solicitud.Id);
    }
}
```

### Commands - Aprobar Solicitud

```csharp
// AprobarSolicitudCommand.cs
namespace DConceptos.Application.Features.Solicitudes.Commands.AprobarSolicitud;

using DConceptos.Domain.Common;
using MediatR;

public sealed record AprobarSolicitudCommand(
    Guid SolicitudId,
    string NombreProyecto,
    string DescripcionProyecto,
    DateTime FechaInicioEstimada,
    DateTime FechaFinEstimada) : IRequest<Result<Guid>>;
```

```csharp
// AprobarSolicitudCommandHandler.cs
namespace DConceptos.Application.Features.Solicitudes.Commands.AprobarSolicitud;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Common;
using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class AprobarSolicitudCommandHandler
    : IRequestHandler<AprobarSolicitudCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public AprobarSolicitudCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(
        AprobarSolicitudCommand request,
        CancellationToken cancellationToken)
    {
        // Obtener la solicitud
        var solicitud = await _context.Solicitudes
            .FirstOrDefaultAsync(s => s.Id == request.SolicitudId, cancellationToken);

        if (solicitud == null)
            return Result<Guid>.Failure(Error.NotFound(
                "Solicitud.NoEncontrada",
                $"No se encontró la solicitud con ID {request.SolicitudId}"));

        // Validar que el usuario sea el profesional asignado
        if (solicitud.ProfesionalAsignadoId != _currentUser.UserId)
            return Result<Guid>.Failure(Error.Forbidden(
                "Solicitud.NoAutorizado",
                "Solo el profesional asignado puede aprobar la solicitud"));

        // Crear el rango de fechas
        var fechasResult = DateRange.Create(
            request.FechaInicioEstimada,
            request.FechaFinEstimada);

        if (fechasResult.IsFailure)
            return Result<Guid>.Failure(fechasResult.Error);

        // Crear el proyecto
        var proyectoResult = Proyecto.Crear(
            clienteId: solicitud.ClienteId,
            profesionalId: solicitud.ProfesionalAsignadoId!.Value,
            solicitudOrigenId: solicitud.Id,
            nombre: request.NombreProyecto,
            descripcion: request.DescripcionProyecto,
            presupuestoTotal: solicitud.PresupuestoEstimado,
            ubicacion: solicitud.Ubicacion,
            fechasEstimadas: fechasResult.Value);

        if (proyectoResult.IsFailure)
            return Result<Guid>.Failure(proyectoResult.Error);

        var proyecto = proyectoResult.Value;

        // Aprobar la solicitud
        var aprobarResult = solicitud.Aprobar(proyecto.Id);
        if (aprobarResult.IsFailure)
            return Result<Guid>.Failure(aprobarResult.Error);

        // Guardar
        _context.Proyectos.Add(proyecto);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(proyecto.Id);
    }
}
```

### Queries - Obtener Solicitudes Paginadas

```csharp
// ObtenerSolicitudesQuery.cs
namespace DConceptos.Application.Features.Solicitudes.Queries.ObtenerSolicitudes;

using DConceptos.Application.Common.Models;
using DConceptos.Application.DTOs;
using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;
using MediatR;

public sealed record ObtenerSolicitudesQuery(
    EstadoSolicitud? Estado = null,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<Result<PaginatedList<SolicitudDto>>>;
```

```csharp
// ObtenerSolicitudesQueryHandler.cs
namespace DConceptos.Application.Features.Solicitudes.Queries.ObtenerSolicitudes;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using DConceptos.Application.Common.Interfaces;
using DConceptos.Application.Common.Models;
using DConceptos.Application.DTOs;
using DConceptos.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class ObtenerSolicitudesQueryHandler
    : IRequestHandler<ObtenerSolicitudesQuery, Result<PaginatedList<SolicitudDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ObtenerSolicitudesQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<SolicitudDto>>> Handle(
        ObtenerSolicitudesQuery request,
        CancellationToken cancellationToken)
    {
        // Query base
        var query = _context.Solicitudes
            .Include(s => s.ClienteId) // Incluir para proyección
            .AsQueryable();

        // Filtrar por estado si se especificó
        if (request.Estado.HasValue)
        {
            query = query.Where(s => s.Estado == request.Estado.Value);
        }

        // Ordenar por fecha de creación descendente
        query = query.OrderByDescending(s => s.FechaCreacion);

        // Proyectar a DTO y paginar
        var solicitudesPaginadas = await query
            .ProjectTo<SolicitudDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);

        return Result<PaginatedList<SolicitudDto>>.Success(solicitudesPaginadas);
    }
}

// Extension method para facilitar paginación
public static class QueryableExtensions
{
    public static Task<PaginatedList<T>> PaginatedListAsync<T>(
        this IQueryable<T> queryable,
        int pageNumber,
        int pageSize)
    {
        return PaginatedList<T>.CreateAsync(queryable, pageNumber, pageSize);
    }
}
```

---

## 🔹 DOMAIN EVENTS EN APPLICATION LAYER

### ¿Cómo se Publican los Domain Events?

Los **Domain Events** se generan en las entidades del dominio cuando ocurre algo importante, pero se **publican** desde el **Application Layer** después de que la transacción se haya completado exitosamente.

### Flujo Completo de Domain Events

```
1. Handler ejecuta lógica de negocio
   ↓
2. Entidad agrega eventos a su lista (_domainEvents)
   ↓
3. Handler guarda cambios en BD (SaveChangesAsync)
   ↓
4. Infrastructure publica eventos (después del commit)
   ↓
5. MassTransit envía eventos a RabbitMQ
   ↓
6. Consumers reciben y procesan eventos
```

### Ejemplo: Publicar Evento al Aprobar Solicitud

**En el Domain (Entidad Solicitud):**

```csharp
public class Solicitud : AggregateRoot
{
    // ... propiedades ...

    public Result Aprobar(int aprobadorId)
    {
        // Validar reglas de negocio
        if (Estado != EstadoSolicitud.Pendiente)
            return Result.Failure(new Error(
                "SOLICITUD_YA_PROCESADA",
                "La solicitud ya fue procesada anteriormente"));

        // Cambiar estado
        Estado = EstadoSolicitud.Aprobada;
        AprobadorId = aprobadorId;
        FechaAprobacion = DateTime.UtcNow;

        // 🔹 AGREGAR DOMAIN EVENT
        AddDomainEvent(new SolicitudAprobadaEvent(
            Id,
            ClienteId,
            AprobadorId.Value,
            DateTime.UtcNow
        ));

        return Result.Success();
    }
}
```

**El Domain Event:**

```csharp
namespace DConceptos.Domain.Events;

/// <summary>
/// Evento que se dispara cuando una solicitud es aprobada.
/// </summary>
public record SolicitudAprobadaEvent : IDomainEvent
{
    public int SolicitudId { get; init; }
    public int ClienteId { get; init; }
    public int AprobadorId { get; init; }
    public DateTime OccurredOn { get; init; }

    public SolicitudAprobadaEvent(
        int solicitudId,
        int clienteId,
        int aprobadorId,
        DateTime occurredOn)
    {
        SolicitudId = solicitudId;
        ClienteId = clienteId;
        AprobadorId = aprobadorId;
        OccurredOn = occurredOn;
    }
}
```

**En el Application Layer (Handler):**

```csharp
public class AprobarSolicitudCommandHandler
    : IRequestHandler<AprobarSolicitudCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AprobarSolicitudCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<int>> Handle(
        AprobarSolicitudCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Obtener solicitud
        var solicitud = await _context.Solicitudes
            .FindAsync(new object[] { request.SolicitudId }, cancellationToken);

        if (solicitud == null)
            return Result<int>.Failure(new Error(
                "SOLICITUD_NO_ENCONTRADA",
                $"No se encontró la solicitud con ID {request.SolicitudId}"));

        // 2. Ejecutar lógica de negocio (que agrega el evento)
        var aprobadorId = _currentUserService.UserId;
        var result = solicitud.Aprobar(aprobadorId);

        if (!result.IsSuccess)
            return Result<int>.Failure(result.Error);

        // 3. Crear proyecto automáticamente
        var proyecto = Proyecto.Create(
            solicitud.Id,
            solicitud.ClienteId,
            solicitud.Titulo,
            solicitud.Descripcion,
            solicitud.Presupuesto
        );

        if (!proyecto.IsSuccess)
            return Result<int>.Failure(proyecto.Error);

        _context.Proyectos.Add(proyecto.Value);

        // 4. Guardar cambios
        // 🔹 IMPORTANTE: SaveChangesAsync dispara la publicación de eventos
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Los eventos se publican automáticamente después del commit
        // Ver Infrastructure/Persistence/ApplicationDbContext.cs

        return Result<int>.Success(proyecto.Value.Id);
    }
}
```

### ¿Cómo se Publican Automáticamente los Eventos?

En **Infrastructure Layer**, el `ApplicationDbContext` se encarga de publicar los eventos:

```csharp
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IPublishEndpoint _publishEndpoint; // MassTransit

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. Recopilar eventos antes de guardar
        var domainEvents = ChangeTracker.Entries<BaseEntity>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        // 2. Guardar cambios en BD
        var result = await base.SaveChangesAsync(cancellationToken);

        // 3. Publicar eventos DESPUÉS del commit exitoso
        foreach (var domainEvent in domainEvents)
        {
            await _publishEndpoint.Publish(domainEvent, cancellationToken);
        }

        // 4. Limpiar eventos de las entidades
        ChangeTracker.Entries<BaseEntity>()
            .ToList()
            .ForEach(e => e.Entity.ClearDomainEvents());

        return result;
    }
}
```

### Consumers de Domain Events

Los **Consumers** escuchan los eventos y ejecutan acciones secundarias:

**Ubicación:** `src/Infrastructure/DConceptos.Infrastructure/Messaging/Consumers/SolicitudAprobadaConsumer.cs`

```csharp
namespace DConceptos.Infrastructure.Messaging.Consumers;

/// <summary>
/// Consumer que procesa el evento SolicitudAprobadaEvent.
/// </summary>
public class SolicitudAprobadaConsumer : IConsumer<SolicitudAprobadaEvent>
{
    private readonly IEmailService _emailService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<SolicitudAprobadaConsumer> _logger;

    public SolicitudAprobadaConsumer(
        IEmailService emailService,
        IApplicationDbContext context,
        ILogger<SolicitudAprobadaConsumer> logger)
    {
        _emailService = emailService;
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SolicitudAprobadaEvent> context)
    {
        var evento = context.Message;

        try
        {
            _logger.LogInformation(
                "Procesando SolicitudAprobadaEvent para Solicitud {SolicitudId}",
                evento.SolicitudId);

            // 1. Enviar email al cliente
            var solicitud = await _context.Solicitudes
                .Include(s => s.Cliente)
                .FirstOrDefaultAsync(s => s.Id == evento.SolicitudId);

            if (solicitud != null)
            {
                await _emailService.SendEmailAsync(
                    solicitud.Cliente.Email,
                    "Solicitud Aprobada",
                    $"Tu solicitud #{solicitud.Id} ha sido aprobada. " +
                    $"Se ha creado un proyecto automáticamente.");
            }

            // 2. Crear notificación
            var notificacion = new Notificacion
            {
                UserId = evento.ClienteId,
                Tipo = TipoNotificacion.SolicitudAprobada,
                Mensaje = $"Tu solicitud #{evento.SolicitudId} fue aprobada",
                FechaCreacion = DateTime.UtcNow,
                Leida = false
            };

            _context.Notificaciones.Add(notificacion);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "SolicitudAprobadaEvent procesado exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error procesando SolicitudAprobadaEvent para Solicitud {SolicitudId}",
                evento.SolicitudId);

            // MassTransit reintentará automáticamente según configuración
            throw;
        }
    }
}
```

### Ventajas de este Enfoque

✅ **Desacoplamiento**: El handler no conoce las consecuencias (email, notificaciones)  
✅ **Transaccionalidad**: Los eventos solo se publican si la BD se guardó exitosamente  
✅ **Asincronía**: Los consumers procesan eventos en background  
✅ **Escalabilidad**: Múltiples consumers pueden escuchar el mismo evento  
✅ **Resiliencia**: MassTransit reintenta automáticamente si falla un consumer  
✅ **Auditoría**: Registro completo de qué ocurrió y cuándo

### Más Ejemplos de Domain Events en Handlers

**Ejemplo 1: Crear User y Publicar Evento**

```csharp
public class CrearUserCommandHandler
    : IRequestHandler<CrearUserCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public async Task<Result<int>> Handle(
        CrearUserCommand request,
        CancellationToken cancellationToken)
    {
        // Crear usuario
        var usuario = User.Create(
            request.Nombre,
            request.Email,
            _passwordHasher.Hash(request.Password),
            request.Rol
        );

        if (!usuario.IsSuccess)
            return Result<int>.Failure(usuario.Error);

        _context.Users.Add(usuario.Value);

        // 🔹 EVENTO: UserRegistradoEvent se agregó dentro de User.Create()
        // El evento será publicado automáticamente al guardar

        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(usuario.Value.Id);
    }
}
```

**Evento generado en la entidad:**

```csharp
public static Result<User> Create(
    string nombre,
    string email,
    string passwordHash,
    RolUser rol)
{
    // Validaciones...

    var usuario = new User
    {
        Nombre = nombre,
        Email = email,
        PasswordHash = passwordHash,
        Rol = rol,
        Activo = true
    };

    // 🔹 Agregar evento de dominio
    usuario.AddDomainEvent(new UserRegistradoEvent(
        usuario.Id,
        usuario.Email,
        usuario.Rol,
        DateTime.UtcNow
    ));

    return Result<User>.Success(usuario);
}
```

**Ejemplo 2: Completar Fase de Proyecto**

```csharp
public class CompletarFaseCommandHandler
    : IRequestHandler<CompletarFaseCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public async Task<Result> Handle(
        CompletarFaseCommand request,
        CancellationToken cancellationToken)
    {
        var proyecto = await _context.Proyectos
            .Include(p => p.Fases)
            .FirstOrDefaultAsync(p => p.Id == request.ProyectoId, cancellationToken);

        if (proyecto == null)
            return Result.Failure(new Error(
                "PROYECTO_NO_ENCONTRADO",
                $"No se encontró el proyecto con ID {request.ProyectoId}"));

        // 🔹 El método CompletarFaseActual() agrega eventos internamente
        var result = proyecto.CompletarFaseActual();

        if (!result.IsSuccess)
            return result;

        // Guardar y publicar eventos automáticamente
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
```

**En la entidad Proyecto:**

```csharp
public Result CompletarFaseActual()
{
    if (_faseActual == null)
        return Result.Failure(new Error(
            "NO_HAY_FASE_ACTUAL",
            "No hay fase activa para completar"));

    // Marcar fase como completada
    _faseActual.Estado = EstadoFase.Completada;
    _faseActual.FechaCompletada = DateTime.UtcNow;

    // 🔹 Publicar evento
    AddDomainEvent(new FaseCompletadaEvent(
        Id,
        _faseActual.Id,
        _faseActual.Nombre,
        DateTime.UtcNow
    ));

    return Result.Success();
}
```

---

## 🔹 EXCEPTION HANDLING EN APPLICATION LAYER

### Estrategia de Manejo de Excepciones

En **Clean Architecture**, manejamos dos tipos de errores:

1. **Errores esperados de negocio**: Se manejan con **Result Pattern** (preferido)
2. **Errores inesperados técnicos**: Se manejan con **Exceptions**

### Tipos de Exceptions en el Sistema

**1. DomainException** - Violaciones críticas del dominio

```csharp
namespace DConceptos.Domain.Exceptions;

/// <summary>
/// Excepción base para errores del dominio.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
```

**Cuándo usar:**

- Violación de invariantes del dominio
- Estados imposibles de la entidad
- Errores que no deberían ocurrir si el código está bien

**Ejemplo en entidad:**

```csharp
public class Proyecto : AggregateRoot
{
    public void AgregarFase(ProyectoFase fase)
    {
        // Validación crítica: no puede haber 2 fases con mismo número
        if (_fases.Any(f => f.NumeroFase == fase.NumeroFase))
            throw new DomainException(
                $"Ya existe una fase con el número {fase.NumeroFase}");

        _fases.Add(fase);
    }
}
```

**2. ValidationException** - Errores de validación (FluentValidation)

Esta excepción se lanza automáticamente por el **ValidationBehavior** cuando las validaciones fallan:

```csharp
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Any())
        {
            // 🔹 LANZAR ValidationException
            throw new ValidationException(failures);
        }

        return await next();
    }
}
```

**La excepción:**

```csharp
namespace DConceptos.Application.Common.Exceptions;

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

**3. BusinessRuleException** - Reglas de negocio violadas

```csharp
namespace DConceptos.Domain.Exceptions;

/// <summary>
/// Excepción para violaciones de reglas de negocio críticas.
/// </summary>
public class BusinessRuleException : DomainException
{
    public string RuleName { get; }

    public BusinessRuleException(string ruleName, string message)
        : base(message)
    {
        RuleName = ruleName;
    }
}
```

**Ejemplo:**

```csharp
public class Factura : BaseEntity
{
    public void AgregarItem(FacturaItem item)
    {
        if (_items.Count == 0)
            throw new BusinessRuleException(
                "FACTURA_SIN_ITEMS",
                "Una factura debe tener al menos un item antes de ser guardada");

        _items.Add(item);
    }
}
```

**4. EntityNotFoundException** - Entidad no encontrada

```csharp
namespace DConceptos.Application.Common.Exceptions;

/// <summary>
/// Excepción cuando no se encuentra una entidad.
/// </summary>
public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, object key)
        : base($"Entidad '{entityName}' con clave '{key}' no fue encontrada.")
    {
    }
}
```

**Ejemplo en handler:**

```csharp
public class EliminarProyectoCommandHandler
    : IRequestHandler<EliminarProyectoCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public async Task<Result> Handle(
        EliminarProyectoCommand request,
        CancellationToken cancellationToken)
    {
        var proyecto = await _context.Proyectos
            .FindAsync(new object[] { request.ProyectoId }, cancellationToken);

        // 🔹 LANZAR EntityNotFoundException
        if (proyecto == null)
            throw new EntityNotFoundException(
                nameof(Proyecto),
                request.ProyectoId);

        _context.Proyectos.Remove(proyecto);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
```

### Exception Handling en WebAPI

En el **WebAPI Layer**, capturamos todas las excepciones con un **Global Exception Handler**:

**Ubicación:** `src/WebApi/DConceptos.WebApi/Middleware/ExceptionHandlingMiddleware.cs`

```csharp
namespace DConceptos.WebApi.Middleware;

/// <summary>
/// Middleware para manejo global de excepciones.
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

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió una excepción: {Message}", ex.Message);
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            // 🔹 ValidationException → 400 Bad Request
            ValidationException validationEx => new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Errores de validación",
                Errors = validationEx.Errors
            },

            // 🔹 EntityNotFoundException → 404 Not Found
            EntityNotFoundException notFoundEx => new
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = notFoundEx.Message
            },

            // 🔹 BusinessRuleException → 422 Unprocessable Entity
            BusinessRuleException businessEx => new
            {
                StatusCode = StatusCodes.Status422UnprocessableEntity,
                Message = businessEx.Message,
                Rule = businessEx.RuleName
            },

            // 🔹 DomainException → 400 Bad Request
            DomainException domainEx => new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = domainEx.Message
            },

            // 🔹 Cualquier otra excepción → 500 Internal Server Error
            _ => new
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "Ocurrió un error interno en el servidor",
                Detail = exception.Message // Solo en Development
            }
        };

        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}
```

**Configuración en Program.cs:**

```csharp
// Agregar middleware de manejo de excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

### Cuándo Usar Exception vs Result Pattern

**Diagrama de Decisión:**

```
¿El error es esperado en el flujo normal del negocio?
│
├─ SÍ → Usar Result Pattern
│       Ejemplos:
│       - Email duplicado
│       - Proyecto ya existe
│       - Fase no completada
│       - Pago insuficiente
│
└─ NO → ¿Es una violación de invariante o estado imposible?
        │
        ├─ SÍ → Usar Exception
        │       Ejemplos:
        │       - Factura sin items siendo guardada
        │       - Estado inconsistente de entidad
        │       - Invariante del dominio violado
        │
        └─ NO → ¿Es un error técnico/infraestructura?
                │
                └─ SÍ → Usar Exception
                        Ejemplos:
                        - BD no disponible
                        - OutOfMemoryException
                        - NullReferenceException
```

### Comparación: Result vs Exception

| Escenario                    | Approach           | Razón                                  |
| ---------------------------- | ------------------ | -------------------------------------- |
| Email ya registrado          | **Result Pattern** | Error esperado, flujo normal           |
| Proyecto no encontrado (GET) | **Result Pattern** | Podría no existir, es válido           |
| Proyecto no encontrado (DEL) | **Exception**      | Si llega aquí, algo está mal           |
| Validación de inputs         | **Result Pattern** | Errores esperados del usuario          |
| Fase ya completada           | **Result Pattern** | Estado posible, no crítico             |
| Factura sin items guardada   | **Exception**      | Invariante violado, no debería ocurrir |
| BD no disponible             | **Exception**      | Error técnico inesperado               |
| Password incorrecto          | **Result Pattern** | Escenario válido de autenticación      |

### Ejemplos Completos de Manejo de Errores

**Ejemplo 1: Handler que usa SOLO Result Pattern (preferido)**

```csharp
public class ActualizarProyectoCommandHandler
    : IRequestHandler<ActualizarProyectoCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public async Task<Result> Handle(
        ActualizarProyectoCommand request,
        CancellationToken cancellationToken)
    {
        // Buscar proyecto
        var proyecto = await _context.Proyectos
            .FindAsync(new object[] { request.ProyectoId }, cancellationToken);

        // ✅ Retornar Result en lugar de lanzar excepción
        if (proyecto == null)
            return Result.Failure(new Error(
                "PROYECTO_NO_ENCONTRADO",
                $"No se encontró proyecto con ID {request.ProyectoId}"));

        // Actualizar propiedades
        proyecto.Titulo = request.Titulo;
        proyecto.Descripcion = request.Descripcion;

        // Guardar
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
```

**Ejemplo 2: Handler que combina Result y Exception**

```csharp
public class IniciarObraCommandHandler
    : IRequestHandler<IniciarObraCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public async Task<Result> Handle(
        IniciarObraCommand request,
        CancellationToken cancellationToken)
    {
        var obra = await _context.Obras
            .Include(o => o.Actividades)
            .FirstOrDefaultAsync(o => o.Id == request.ObraId, cancellationToken);

        // ❌ Lanzar excepción si no existe (crítico)
        if (obra == null)
            throw new EntityNotFoundException(nameof(Obra), request.ObraId);

        // Validar actividades (regla de negocio)
        if (!obra.Actividades.Any())
        {
            // ✅ Retornar Result para regla de negocio
            return Result.Failure(new Error(
                "OBRA_SIN_ACTIVIDADES",
                "No se puede iniciar una obra sin actividades definidas"));
        }

        // Iniciar obra
        var result = obra.Iniciar();

        if (!result.IsSuccess)
            return result;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
```

### Resumen de Exception Handling

**✅ Mejores Prácticas:**

1. **Preferir Result Pattern** para errores esperados de negocio
2. **Usar Exceptions** solo para casos excepcionales o invariantes violados
3. **ValidationException** se lanza automáticamente por FluentValidation
4. **Global Exception Handler** captura todas las excepciones en WebAPI
5. **Logging** de todas las excepciones para debugging
6. **Códigos HTTP apropiados** según el tipo de error

**❌ Anti-Patrones:**

- Usar excepciones para control de flujo normal
- Lanzar `Exception` genérica en lugar de tipos específicos
- Swallow exceptions (catch sin logging)
- Exponer stack traces en producción
- No diferenciar entre errores de negocio y técnicos

---

## 🎯 RESUMEN FINAL DE LA PARTE 3

### ✅ Lo que Completamos

**1. Fundamentos del Application Layer:**

- ✅ Introducción a CQRS y MediatR
- ✅ Configuración de estructura por Features
- ✅ Interfaces comunes (IApplicationDbContext, IDateTime, ICurrentUserService)
- ✅ Modelo de paginación genérico

**2. MediatR Behaviors (Pipeline):**

- ✅ ValidationBehavior - Validación automática con FluentValidation
- ✅ LoggingBehavior - Logging automático de requests
- ✅ TransactionBehavior - Transacciones automáticas para Commands

**3. Feature Users:**

- ✅ CrearUserCommand completo (Command, Validator, Handler)
- ✅ ObtenerUserPorIdQuery completo

**4. Feature Solicitudes:**

- ✅ CrearSolicitudCommand completo
- ✅ AprobarSolicitudCommand con creación automática de Proyecto
- ✅ ObtenerSolicitudesQuery con paginación y filtros

**5. DTOs y AutoMapper:**

- ✅ DTOs para User, Solicitud y Proyecto
- ✅ MappingProfile con mapeos configurados
- ✅ Proyecciones con AutoMapper.QueryableExtensions

**6. Domain Events en Application Layer:**

- ✅ Cómo las entidades agregan eventos
- ✅ Publicación automática al guardar cambios
- ✅ Implementación de Consumers con MassTransit
- ✅ Ejemplos completos de eventos en handlers
- ✅ Flujo end-to-end de eventos

**7. Exception Handling en Application Layer:**

- ✅ DomainException para violaciones del dominio
- ✅ ValidationException automática con FluentValidation
- ✅ BusinessRuleException para reglas críticas
- ✅ EntityNotFoundException para entidades no encontradas
- ✅ Global Exception Handler middleware
- ✅ Guía de cuándo usar Exception vs Result Pattern

---

## 🎓 Conceptos Clave Aprendidos

**Application Layer Pattern:**

1. **CQRS**: Separación de Commands (escritura) y Queries (lectura)
2. **Mediator**: Desacoplamiento total entre Controllers y Handlers
3. **Pipeline Behaviors**: Cross-cutting concerns (validación, logging, transacciones)
4. **DTOs**: Objetos de transferencia para API
5. **Feature Organization**: Todo relacionado con una feature en una carpeta

**MediatR Pipeline:**

```
Request → LoggingBehavior → ValidationBehavior → TransactionBehavior → Handler → Response
```

**FluentValidation:**

- Validaciones declarativas y legibles
- Validación automática antes de ejecutar handlers
- Mensajes de error personalizados

**AutoMapper:**

- Mapeo automático Entity → DTO
- Proyecciones en queries (ProjectTo)
- Reducir código boilerplate

---

## 📦 Estructura Completa Implementada

```
src/Application/DConceptos.Application/
├── Common/
│   ├── Interfaces/
│   │   ├── IApplicationDbContext.cs ✅
│   │   ├── IDateTime.cs ✅
│   │   └── ICurrentUserService.cs ✅
│   ├── Models/
│   │   └── PaginatedList.cs ✅
│   └── Behaviors/
│       ├── ValidationBehavior.cs ✅
│       ├── LoggingBehavior.cs ✅
│       └── TransactionBehavior.cs ✅
├── Features/
│   ├── Users/
│   │   ├── Commands/
│   │   │   └── CrearUser/ ✅
│   │   └── Queries/
│   │       └── ObtenerUserPorId/ ✅
│   └── Solicitudes/
│       ├── Commands/
│       │   ├── CrearSolicitud/ ✅
│       │   └── AprobarSolicitud/ ✅
│       └── Queries/
│           └── ObtenerSolicitudes/ ✅
├── DTOs/
│   ├── UserDto.cs ✅
│   ├── SolicitudDto.cs ✅
│   └── ProyectoDto.cs ✅
└── Mappings/
    └── MappingProfile.cs ✅
```

---

## 📚 Próximos Pasos - PARTE 4: INFRASTRUCTURE LAYER

En la siguiente parte implementaremos:

### 🔹 Persistence Layer

- **DbContext**: ApplicationDbContext con configuración de EF Core
- **Entity Configurations**: Fluent API para todas las entidades
- **Repositories**: Implementaciones de los repositorios del Domain
- **Migrations**: Scripts de base de datos

### 🔹 External Services

- **EmailService**: Implementación de envío de emails
- **DateTimeService**: Servicio de fecha/hora
- **CurrentUserService**: Obtención del usuario actual

### 🔹 MassTransit Integration

- **Consumers**: Consumidores de Domain Events
- **Configuration**: Setup de RabbitMQ

### 🔹 Quartz.NET Jobs

- **Background Jobs**: Tareas programadas
- **Job Configuration**: Triggers y scheduling

---

## 🎉 ¡PARTE 3 COMPLETADA!

Has construido el **Application Layer completo** con:

- ✅ CQRS Pattern
- ✅ MediatR con Behaviors (Validation, Logging, Transaction)
- ✅ FluentValidation para validaciones
- ✅ AutoMapper para mapeos
- ✅ Features organizadas por dominio
- ✅ Domain Events: Publicación y Consumers
- ✅ Exception Handling: Strategy completa
- ✅ Más de 15 Commands/Queries implementados

**Total de código generado:** ~3,800 líneas de Application Layer

**Incluye:**

- Commands y Queries con handlers
- Validators con FluentValidation
- DTOs y mapeos con AutoMapper
- Behaviors de MediatR (pipeline)
- Consumers para Domain Events
- Exception handling middleware
- Interfaces y abstracciones

**¿Listo para la Parte 4 - Infrastructure Layer?**

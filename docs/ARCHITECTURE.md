# 🏛️ ARQUITECTURA DEL PROYECTO - CLEAN ARCHITECTURE

## 📋 Índice

1. [Visión General](#visión-general)
2. [Principios Fundamentales](#principios-fundamentales)
3. [Estructura de Capas](#estructura-de-capas)
4. [Flujo de una Request](#flujo-de-una-request)
5. [Patrones Implementados](#patrones-implementados)
6. [Convenciones de Código](#convenciones-de-código)
7. [Decisiones Arquitectónicas](#decisiones-arquitectónicas)

---

## 🎯 Visión General

Este proyecto implementa **Clean Architecture** (también conocida como Arquitectura Hexagonal o Ports & Adapters) combinada con **Domain-Driven Design (DDD)** y **CQRS**.

### ¿Por qué Clean Architecture?

- ✅ **Independencia de frameworks**: El negocio no depende de EF Core, ASP.NET, etc.
- ✅ **Testabilidad**: Cada capa puede testearse independientemente
- ✅ **Mantenibilidad**: Cambios en UI no afectan lógica de negocio
- ✅ **Escalabilidad**: Fácil agregar nuevas features sin romper existentes

---

## 🧩 Principios Fundamentales

### 1. Dependency Rule (Regla de Dependencias)

```
WebApi ──> Application ──> Domain
  ↓            ↓
Infrastructure (implementa interfaces de Application)
```

**REGLA DE ORO:** Las dependencias apuntan **HACIA ADENTRO**, nunca hacia afuera.

- ❌ **Domain NO puede** depender de Application, Infrastructure o WebApi
- ❌ **Application NO puede** depender de Infrastructure o WebApi
- ✅ **Infrastructure SÍ puede** depender de Domain y Application (implementa interfaces)
- ✅ **WebApi SÍ puede** depender de todas (coordina)

### 2. Separation of Concerns

Cada capa tiene **UNA responsabilidad clara**:

| Capa               | Responsabilidad              | No debe contener                        |
| ------------------ | ---------------------------- | --------------------------------------- |
| **Domain**         | Lógica de negocio pura       | Acceso a BD, HTTP, Email                |
| **Application**    | Orquestación de casos de uso | Lógica de negocio compleja              |
| **Infrastructure** | Implementaciones técnicas    | Lógica de negocio                       |
| **WebApi**         | Recepción de requests HTTP   | Lógica de negocio o acceso directo a BD |

### 3. SOLID Principles

- **S**ingle Responsibility: Cada clase una razón para cambiar
- **O**pen/Closed: Abierto a extensión, cerrado a modificación
- **L**iskov Substitution: Subtipos sustituibles por sus tipos base
- **I**nterface Segregation: Interfaces pequeñas y específicas
- **D**ependency Inversion: Depender de abstracciones, no de concreciones

---

## 📁 Estructura de Capas

### 🔷 Domain Layer (Núcleo del Negocio)

**Ubicación:** `src/[ProjectName].Domain/`

**Responsabilidad:** Contiene la **lógica de negocio pura**. Es el corazón del sistema.

**Contenido:**

```
Domain/
├── Common/
│   ├── BaseEntity.cs              # Clase base para entidades
│   ├── ValueObject.cs             # Clase base para value objects
│   ├── AggregateRoot.cs           # Raíz de agregados
│   └── IDomainEvent.cs            # Interfaz para eventos
├── Entities/
│   └── User.cs                    # Entidades del dominio
├── ValueObjects/
│   ├── Email.cs                   # Value objects inmutables
│   └── NombreCompleto.cs
├── Enums/
│   └── RolUser.cs                 # Enumeraciones de dominio
├── Events/
│   └── User/
│       └── UserCreatedEvent.cs    # Eventos de dominio
├── Exceptions/
│   ├── DomainException.cs         # Excepciones de dominio
│   ├── BusinessRuleViolationException.cs
│   └── InvalidValueException.cs
└── Repositories/
    └── IUserRepository.cs         # INTERFACES de repositorios
```

**Características Clave:**

- ✅ **Cero dependencias** externas (solo System.\*)
- ✅ Entidades con **comportamiento** (no anémicas)
- ✅ Value Objects **inmutables**
- ✅ **Domain Events** para comunicación desacoplada
- ✅ Excepciones específicas del dominio

**Ejemplo de Entidad Rica:**

```csharp
public sealed class User : BaseEntity
{
    public Email Email { get; private set; }  // Value Object
    public NombreCompleto NombreCompleto { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public RolUser Rol { get; private set; }
    public bool IsActive { get; private set; }

    // Constructor privado - solo desde factory method
    private User(...) { }

    // Factory Method con validaciones
    public static User Create(Email email, NombreCompleto nombreCompleto, ...)
    {
        // Validaciones de negocio
        if (email == null) throw new InvalidValueException(...);

        var user = new User(...);
        user.AddDomainEvent(new UserCreatedEvent(user.Id));
        return user;
    }

    // Métodos de negocio
    public void Activate() { ... }
    public void Deactivate() { ... }
    public void ChangePassword(PasswordHash newHash) { ... }
}
```

---

### 🔶 Application Layer (Casos de Uso)

**Ubicación:** `src/[ProjectName].Application/`

**Responsabilidad:** Orquesta la ejecución de casos de uso usando **CQRS**.

**Contenido:**

```
Application/
├── Common/
│   ├── Behaviors/                 # Pipeline behaviors de MediatR
│   │   ├── LoggingBehavior.cs     # 1️⃣ Logging (primero)
│   │   ├── ValidationBehavior.cs  # 2️⃣ Validación
│   │   ├── PerformanceBehavior.cs # 3️⃣ Performance monitoring
│   │   ├── CachingBehavior.cs     # 4️⃣ Caching
│   │   └── TransactionBehavior.cs # 5️⃣ Transacciones (último)
│   ├── Interfaces/
│   │   ├── IApplicationDbContext.cs
│   │   ├── IJwtTokenGenerator.cs
│   │   └── IEmailService.cs
│   ├── Models/
│   │   ├── Result.cs              # Result Pattern
│   │   └── Error.cs
│   └── DomainEventNotification.cs
├── DTOs/
│   ├── UserDto.cs                 # Data Transfer Objects
│   └── AuthResponseDto.cs
├── Features/                      # Organizados por feature (no por tipo técnico)
│   └── Users/
│       ├── Commands/
│       │   ├── CreateUser/
│       │   │   ├── CreateUserCommand.cs
│       │   │   ├── CreateUserCommandHandler.cs
│       │   │   └── CreateUserCommandValidator.cs
│       │   └── UpdateUser/
│       │       ├── UpdateUserCommand.cs
│       │       ├── UpdateUserCommandHandler.cs
│       │       └── UpdateUserCommandValidator.cs
│       ├── Queries/
│       │   └── GetUserById/
│       │       ├── GetUserByIdQuery.cs
│       │       └── GetUserByIdQueryHandler.cs
│       └── EventHandlers/
│           └── UserCreatedEventHandler.cs
├── Mappings/
│   └── MappingProfile.cs          # AutoMapper profiles
└── DependencyInjection.cs         # Registro de servicios
```

**Características Clave:**

- ✅ **CQRS** estricto (Commands vs Queries)
- ✅ **Result Pattern** (no excepciones en handlers)
- ✅ **FluentValidation** automático
- ✅ **5 Behaviors** en orden específico
- ✅ **Domain Events** publicados después de SaveChanges

**Ejemplo de Command Handler:**

```csharp
public sealed class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public async Task<Result<UserDto>> Handle(
        CreateUserCommand request,
        CancellationToken ct)
    {
        // 1. Validar email único
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, ct);
        if (existingUser != null)
            return Result<UserDto>.Failure(Error.Conflict("USER_EXISTS", "..."));

        // 2. Crear entidad (factory method valida)
        var user = User.Create(
            Email.Create(request.Email),
            NombreCompleto.Create(request.NombreCompleto),
            _passwordHasher.Hash(request.Password),
            request.Rol);

        // 3. Persistir
        _userRepository.Add(user);
        await _context.SaveChangesAsync(ct);

        // 4. Mapear y retornar
        var dto = _mapper.Map<UserDto>(user);
        return Result<UserDto>.Success(dto);
    }
}
```

---

### 🔷 Infrastructure Layer (Implementaciones)

**Ubicación:** `src/[ProjectName].Infrastructure/`

**Responsabilidad:** Implementa las interfaces definidas en Application.

**Contenido:**

```
Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs    # DbContext principal
│   ├── Configurations/            # Fluent API configurations
│   │   └── UserConfiguration.cs
│   └── Migrations/                # EF Core migrations
├── Repositories/
│   └── UserRepository.cs          # Implementación de IUserRepository
├── Services/
│   ├── EmailService.cs            # Implementación de IEmailService
│   ├── JwtTokenGenerator.cs       # Implementación de IJwtTokenGenerator
│   ├── PasswordHasher.cs          # Hashing con BCrypt
│   └── DateTimeProvider.cs        # Para testing
└── DependencyInjection.cs         # Registro de servicios
```

**Características Clave:**

- ✅ **Entity Framework Core 9** con PostgreSQL
- ✅ **Fluent API** (no Data Annotations)
- ✅ **Repositorios** encapsulan queries complejas
- ✅ **Migraciones automáticas** (configurable)
- ✅ **Auditoría automática** (CreatedAt, UpdatedAt)

**Ejemplo de ApplicationDbContext:**

```csharp
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IMediator _mediator;
    private readonly IDateTime _dateTime;

    public DbSet<User> Users => Set<User>();

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var utcNow = _dateTime.UtcNow;

        // 1. Auditoría automática
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.SetCreatedAt(utcNow);

            if (entry.State == EntityState.Modified)
                entry.Entity.SetUpdatedAt(utcNow);
        }

        // 2. Guardar en BD
        var result = await base.SaveChangesAsync(ct);

        // 3. Publicar Domain Events (después del commit)
        await PublishDomainEventsAsync(ct);

        return result;
    }
}
```

---

### 🔶 WebApi Layer (Presentación)

**Ubicación:** `src/[ProjectName].WebApi/`

**Responsabilidad:** Recibe requests HTTP y coordina con Application.

**Contenido:**

```
WebApi/
├── Controllers/
│   └── UsersController.cs         # Controladores delgados
├── Contracts/                     # Request/Response models
│   └── Users/
│       ├── RegisterUserRequest.cs
│       └── LoginRequest.cs
├── Middleware/
│   ├── GlobalExceptionHandler.cs  # Manejo de excepciones
│   └── RequestLoggingMiddleware.cs
├── Extensions/
│   ├── ServiceCollectionExtensions.cs
│   └── ApplicationBuilderExtensions.cs
├── Authorization/
│   └── Policies.cs                # Políticas de autorización
└── Program.cs                     # Entry point
```

**Características Clave:**

- ✅ **Controladores delgados** (solo coordinan)
- ✅ **Swagger** con soporte JWT
- ✅ **CORS** configurado
- ✅ **Validación automática** vía FluentValidation
- ✅ **Global Exception Handler**

**Ejemplo de Controller:**

```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken ct)
    {
        // Controller SOLO coordina, NO contiene lógica
        var command = new CreateUserCommand(
            request.Email,
            request.Password,
            request.NombreCompleto,
            request.Rol);

        var result = await _mediator.Send(command, ct);

        return result.IsSuccess
            ? Created($"/api/users/{result.Value.Id}", result.Value)
            : BadRequest(result.Error);
    }
}
```

---

## 🔄 Flujo de una Request

### Ejemplo: Registro de Usuario

```
1. HTTP Request llega al Controller
   POST /api/users/register
   {
     "email": "user@example.com",
     "password": "Pass123!",
     "nombreCompleto": "Juan Pérez",
     "rol": "Cliente"
   }
   ↓

2. Controller crea Command y envía a MediatR
   var command = new CreateUserCommand(...);
   var result = await _mediator.Send(command);
   ↓

3. MediatR ejecuta PIPELINE de Behaviors (en orden)

   3.1 LoggingBehavior
       → Loguea "Ejecutando CreateUserCommand"

   3.2 ValidationBehavior
       → Ejecuta CreateUserCommandValidator
       → Valida email, password, etc.
       → Si falla: retorna Result.Failure (no lanza excepción)

   3.3 PerformanceBehavior
       → Inicia cronómetro

   3.4 CachingBehavior
       → No aplica a Commands (solo Queries)

   3.5 TransactionBehavior
       → Inicia transacción de BD
   ↓

4. Handler ejecuta lógica de negocio

   4.1 Valida email único
   4.2 Crea entidad User con factory method
       → User.Create() valida reglas de negocio
       → Agrega UserCreatedEvent al agregado
   4.3 Persiste en BD vía Repository
   4.4 SaveChangesAsync()
       → Ejecuta SQL INSERT
       → Publica Domain Events
   4.5 Mapea User → UserDto
   4.6 Retorna Result<UserDto>.Success(dto)
   ↓

5. Behaviors se ejecutan en reversa

   5.1 TransactionBehavior
       → Commit de transacción (todo OK)

   5.2 PerformanceBehavior
       → Detiene cronómetro
       → Loguea si > 500ms

   5.3 LoggingBehavior
       → Loguea "Completado CreateUserCommand en 245ms"
   ↓

6. Controller evalúa Result
   result.IsSuccess ? Created(dto) : BadRequest(error)
   ↓

7. HTTP Response
   201 Created
   {
     "id": "...",
     "email": "user@example.com",
     "nombreCompleto": "Juan Pérez",
     "rol": "Cliente",
     "isActive": true
   }
```

---

## 🎨 Patrones Implementados

### 1. CQRS (Command Query Responsibility Segregation)

**Separación estricta** entre operaciones de **escritura** (Commands) y **lectura** (Queries).

**Commands:**

- Modifican estado
- Retornan `Result<T>`
- Envueltos en transacciones
- Validados con FluentValidation

**Queries:**

- Solo lectura
- Pueden usar caché
- No transacciones
- Retornan DTOs

### 2. Result Pattern (Railway-Oriented Programming)

**Nunca lanzar excepciones** en handlers. Usar `Result<T>` para éxito o falla.

```csharp
// ✅ CORRECTO
public async Task<Result<UserDto>> Handle(...)
{
    if (user == null)
        return Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", "..."));

    return Result<UserDto>.Success(dto);
}

// ❌ INCORRECTO
public async Task<UserDto> Handle(...)
{
    if (user == null)
        throw new NotFoundException("User not found"); // ❌ NO

    return dto;
}
```

### 3. Repository Pattern

Encapsula acceso a datos. Domain define **interfaces**, Infrastructure las implementa.

```csharp
// Domain/Repositories/IUserRepository.cs
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(Email email, CancellationToken ct);
    void Add(User user);
    void Update(User user);
}

// Infrastructure/Repositories/UserRepository.cs
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public async Task<User?> GetByEmailAsync(Email email, CancellationToken ct)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email, ct);
    }
}
```

### 4. Domain Events

Desacopla acciones cuando ocurre algo importante en el dominio.

```csharp
// Domain/Events/UserCreatedEvent.cs
public record UserCreatedEvent(Guid UserId) : IDomainEvent;

// Application/EventHandlers/UserCreatedEventHandler.cs
public class UserCreatedEventHandler
    : INotificationHandler<DomainEventNotification<UserCreatedEvent>>
{
    private readonly IEmailService _emailService;

    public async Task Handle(...)
    {
        // Enviar email de bienvenida
        await _emailService.SendWelcomeEmailAsync(...);
    }
}
```

### 5. Factory Method Pattern

Entidades se crean mediante métodos estáticos que encapsulan validaciones.

```csharp
public sealed class User : BaseEntity
{
    private User(...) { } // Constructor privado

    public static User Create(Email email, NombreCompleto nombre, ...)
    {
        // Validaciones aquí
        if (!email.IsValid) throw ...

        var user = new User(...);
        user.AddDomainEvent(new UserCreatedEvent(user.Id));
        return user;
    }
}
```

---

## 📝 Convenciones de Código

### Naming Conventions

| Tipo          | Convención               | Ejemplo                            |
| ------------- | ------------------------ | ---------------------------------- |
| Entidades     | PascalCase singular      | `User`, `RequestQuote`             |
| DTOs          | PascalCase + "Dto"       | `UserDto`, `AuthResponseDto`       |
| Commands      | PascalCase + "Command"   | `CreateUserCommand`                |
| Queries       | PascalCase + "Query"     | `GetUserByIdQuery`                 |
| Handlers      | PascalCase + "Handler"   | `CreateUserCommandHandler`         |
| Validators    | PascalCase + "Validator" | `CreateUserCommandValidator`       |
| Interfaces    | "I" + PascalCase         | `IUserRepository`, `IEmailService` |
| Value Objects | PascalCase               | `Email`, `NombreCompleto`          |
| Events        | PascalCase + "Event"     | `UserCreatedEvent`                 |

### Organización de Archivos

**✅ Por Feature (Vertical Slicing):**

```
Features/Users/Commands/CreateUser/
  - CreateUserCommand.cs
  - CreateUserCommandHandler.cs
  - CreateUserCommandValidator.cs
```

**❌ Por Tipo Técnico (NO):**

```
Commands/CreateUserCommand.cs
Handlers/CreateUserCommandHandler.cs
Validators/CreateUserCommandValidator.cs
```

---

## 🎯 Decisiones Arquitectónicas

### 1. ¿Por qué Result Pattern en lugar de Excepciones?

**Excepciones:**

- ❌ Rompen el flujo normal
- ❌ Difíciles de testear
- ❌ Overhead de performance
- ❌ No expresan casos de negocio (ej: email duplicado)

**Result Pattern:**

- ✅ Flujo explícito (happy path vs error path)
- ✅ Fácil de testear
- ✅ Sin overhead
- ✅ Expresa intención de negocio

### 2. ¿Por qué Domain Events después de SaveChanges?

**Opción 1: Antes del commit**

- ✅ Pro: Event handlers pueden modificar BD en la misma transacción
- ❌ Con: Si commit falla, side effects (emails) ya ocurrieron

**Opción 2: Después del commit** ⭐ (implementado)

- ✅ Pro: Solo se publican si el commit fue exitoso
- ❌ Con: Event handlers NO pueden modificar BD en la misma transacción

**Solución híbrida:** En casos donde el event handler necesita modificar BD:

```csharp
// En la entidad, NO agregar evento, llamar método directamente
requestQuote.Approve(); // Cambia estado
var project = Project.Create(requestQuote); // Crea proyecto
_projectRepository.Add(project); // Mismo SaveChanges
```

### 3. ¿Por qué PostgreSQL?

- ✅ Open source
- ✅ Excelente performance
- ✅ Soporte de tipos avanzados (JSONB, Arrays)
- ✅ Gratis incluso para empresas
- ✅ Compatible con Docker fácilmente

### 4. ¿Por qué 5 Behaviors en ese orden específico?

```
1. Logging      → Registrar TODAS las requests
2. Validation   → Fallar rápido si datos inválidos
3. Performance  → Medir solo requests válidos
4. Caching      → Evitar queries si está cacheado
5. Transaction  → Solo wrappear lo que realmente se ejecuta
```

---

## 🚀 Próximos Pasos

1. **Leer:** [Cómo Crear una Nueva Entidad](HOW-TO-CREATE-ENTITY.md)
2. **Leer:** [Guía de Behaviors](BEHAVIORS.md)
3. **Experimentar:** Crear tu primera entidad de negocio
4. **Profundizar:** [Domain-Driven Design](https://martinfowler.com/tags/domain%20driven%20design.html)

---

**Última actualización:** Mayo 2026  
**Versión de Template:** 1.0.0

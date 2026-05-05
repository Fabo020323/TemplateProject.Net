# 📘 GUÍA COMPLETA - ENTIDAD USUARIO EN CLEAN ARCHITECTURE

> ⚠️ **IMPORTANTE**: Archivos marcados con ✅ deben ser implementados | 📘 son ejemplos explicativos

---

## 🎯 NOTA IMPORTANTE SOBRE Result Pattern

**Result Pattern NO va en Domain Layer**

| ❌ Ubicación INCORRECTA       | ✅ Ubicación CORRECTA          |
| ----------------------------- | ------------------------------ |
| ~~`Domain/Common/Result.cs`~~ | `Application/Common/Result.cs` |

**¿Por qué?**

- **Domain Layer**: Solo lógica de negocio + excepciones
- **Application Layer**: Orquestación + Result Pattern (convierte excepciones → Results)
- **API Layer**: Convierte Results → HTTP Responses

Ver [MIGRACION_RESULT_PATTERN.md](MIGRACION_RESULT_PATTERN.md) para detalles completos.

---

## 📋 ÍNDICE

1. [Resumen de Archivos a Implementar](#resumen-de-archivos-a-implementar)
2. [Introducción y Panorama General](#introducción-y-panorama-general)
3. [DOMAIN LAYER - La Capa de Dominio](#domain-layer)
   - [Entidad User](#entidad-usuario)
   - [Value Objects Relacionados](#value-objects-relacionados)
   - [Enums Relacionados](#enums-relacionados)
   - [Domain Exceptions](#domain-exceptions)
   - [Domain Events](#domain-events)
   - [Repository Interface](#repository-interface)
4. [APPLICATION LAYER - La Capa de Aplicación](#application-layer)
   - [Commands](#commands)
   - [Queries](#queries)
   - [DTOs](#dtos)
   - [Validators](#validators)
   - [Mappings](#mappings)
5. [INFRASTRUCTURE LAYER - La Capa de Infraestructura](#infrastructure-layer)
   - [EF Core Configuration](#ef-core-configuration)
   - [Repository Implementation](#repository-implementation)
   - [DbContext](#dbcontext)
6. [PRESENTATION LAYER - La Capa de Presentación](#presentation-layer)
   - [Controllers](#controllers)
   - [JWT Authentication](#jwt-authentication)
   - [Authorization](#authorization)
7. [Flujo Completo de Casos de Uso](#flujo-completo-de-casos-de-uso)
8. [Diagramas y Visualizaciones](#diagramas-y-visualizaciones)

---

## 📝 RESUMEN DE ARCHIVOS A IMPLEMENTAR

### ✅ DOMAIN LAYER (`src/DConceptos_APK.Domain/`)

#### Carpeta: `Entities/`

- ✅ `User.cs` - Entidad usuario con lógica de negocio

#### Carpeta: `ValueObjects/`

- ✅ `Email.cs` - Value object para emails validados

#### Carpeta: `Enums/`

- ✅ `RolUser.cs` - Enum con roles del sistema

#### Carpeta: `Exceptions/`

- ✅ `DomainException.cs` - Excepción base del dominio
- ✅ `InvalidValueException.cs` - Para validaciones de valores
- ✅ `BusinessRuleViolationException.cs` - Para reglas de negocio

#### Carpeta: `Events/User/`

- ✅ `UserRegistradoEvent.cs`
- ✅ `UserRolCambiadoEvent.cs`
- ✅ `UserDesactivadoEvent.cs`
- ✅ `UserActivadoEvent.cs`
- ✅ `UserPasswordCambiadoEvent.cs`

#### Carpeta: `Repositories/`

- ✅ `IUserRepository.cs` - Interface del repositorio

---

### ✅ APPLICATION LAYER (`src/DConceptos_APK.Application/`)

#### Carpeta: `Features/Users/Commands/CrearUser/`

- ✅ `CrearUserCommand.cs`
- ✅ `CrearUserCommandValidator.cs`
- ✅ `CrearUserCommandHandler.cs`

#### Carpeta: `Features/Users/Queries/ObtenerUserPorId/`

- ✅ `ObtenerUserPorIdQuery.cs`
- ✅ `ObtenerUserPorIdQueryHandler.cs`

#### Carpeta: `Common/Interfaces/`

- ✅ `IPasswordService.cs` - Interfaz para servicio de contraseñas (Inversión de Dependencias)

#### Carpeta: `DTOs/`

- ✅ `UserDto.cs` - DTO para transferencia de datos

#### Carpeta: `Mappings/`

- ✅ `MappingProfile.cs` - Configuración de AutoMapper

---

### ✅ INFRASTRUCTURE LAYER (`src/DConceptos_APK.Infrastructure/`)

#### Carpeta: `Persistence/Configurations/`

- ✅ `UserConfiguration.cs` - Configuración EF Core

#### Carpeta: `Persistence/`

- ✅ `ApplicationDbContext.cs` - DbContext principal

#### Carpeta: `Repositories/`

- ✅ `UserRepository.cs` - Implementación del repositorio

#### Carpeta: `Services/`

- ✅ `PasswordService.cs` - Implementación de IPasswordService usando Identity (RECOMENDADO)
- ✅ `CustomPasswordService.cs` - Implementación personalizada sin Identity (OPCIONAL)

#### Raíz:

- ✅ `DependencyInjection.cs` - Registro de servicios de Infrastructure

---

### ✅ PRESENTATION LAYER (`src/DConceptos_APK.WebApi/`)

#### Carpeta: `Controllers/`

- ✅ `UsersController.cs` - API endpoints de usuarios
- ✅ `AuthController.cs` - API endpoints de autenticación

#### Carpeta: `Services/`

- ✅ `IJwtTokenGenerator.cs` - Interface generador JWT
- ✅ `JwtTokenGenerator.cs` - Implementación JWT

#### Raíz:

- ✅ `Program.cs` - Configuración de servicios y middleware
- ✅ `appsettings.json` - Configuración JWT

---

## 🎯 INTRODUCCIÓN Y PANORAMA GENERAL

> ⚠️ **IMPORTANTE**: Este documento contiene códigos marcados con ✅ que deben ser implementados.
> Los códigos sin marca o con 📘 son EJEMPLOS de uso y diagramas explicativos.

### ¿Qué es la Entidad User?

La entidad **User** representa a todos los usuarios del sistema DConceptos. Es una **entidad independiente** (no es agregado) que maneja la autenticación, autorización y perfiles de usuario.

**Roles soportados:**

- **SuperAdmin**: Administrador del sistema completo (acceso total)
- **Administrador**: Gestiona usuarios y configuraciones
- **ProfesionalTecnico**: Arquitectos/Ingenieros que ejecutan proyectos
- **Cliente**: Solicita servicios y aprueba entregables

### Arquitectura General

```
┌─────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                        │
│  Controllers → UsersController, AuthController            │
│  JWT Authentication, Authorization Policies                  │
└─────────────────────┬───────────────────────────────────────┘
                      │ HTTP Requests/Responses
┌─────────────────────▼───────────────────────────────────────┐
│                   APPLICATION LAYER                          │
│  Commands → CrearUser, CambiarRol, ActualizarUser     │
│  Queries → ObtenerUserPorId, ObtenerUsers             │
│  DTOs → UserDto                                          │
│  Validators → CrearUserCommandValidator                  │
└─────────────────────┬───────────────────────────────────────┘
                      │ Orquestación
┌─────────────────────▼───────────────────────────────────────┐
│                     DOMAIN LAYER                             │
│  Entidad → User                                          │
│  Value Objects → Email                                      │
│  Enums → RolUser                                         │
│  Domain Events → UserRegistradoEvent, etc.               │
│  Exceptions → InvalidValueException, BusinessRuleViolation  │
│  Repository Interface → IUserRepository                  │
└─────────────────────┬───────────────────────────────────────┘
                      │ Abstracción
┌─────────────────────▼───────────────────────────────────────┐
│                  INFRASTRUCTURE LAYER                        │
│  EF Configuration → UserConfiguration                    │
│  Repository Implementation → UserRepository              │
│  DbContext → ApplicationDbContext                           │
└─────────────────────┬───────────────────────────────────────┘
                      │ Persistencia
┌─────────────────────▼───────────────────────────────────────┐
│                     DATABASE                                 │
│  PostgreSQL → Tabla Users                                │
└─────────────────────────────────────────────────────────────┘
```

---

## 📦 DOMAIN LAYER

### 1. Entidad User

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Entities/User.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;
using DConceptos.Domain.ValueObjects;
using DConceptos.Domain.Events.User;
using DConceptos.Domain.Exceptions;

/// <summary>
/// Entidad que representa un usuario del sistema DConceptos.
/// </summary>
/// <remarks>
/// User puede tener uno de cuatro roles:
/// - SuperAdmin: Administración total del sistema
/// - Administrador: Gestión de usuarios y configuraciones
/// - ProfesionalTecnico: Arquitecto/Ingeniero que ejecuta proyectos
/// - Cliente: Solicita servicios y aprueba entregables
///
/// Reglas de negocio:
/// - Email debe ser único en el sistema
/// - Un usuario puede cambiar de rol (excepto SuperAdmin)
/// - Solo usuarios activos pueden autenticarse
/// - Solo SuperAdmin puede cambiar roles de usuarios
/// - No se puede modificar el rol de SuperAdmin
/// - No se pueden crear nuevos SuperAdmin manualmente
/// </remarks>
public sealed class User : BaseEntity
{
    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string NombreCompleto { get; private set; }

    /// <summary>
    /// Email único del usuario (usado para autenticación).
    /// </summary>
    public Email Email { get; private set; }

    /// <summary>
    /// Hash de la contraseña (nunca se almacena en texto plano).
    /// </summary>
    public string PasswordHash { get; private set; }

    /// <summary>
    /// Rol actual del usuario en el sistema.
    /// </summary>
    public RolUser Rol { get; private set; }

    /// <summary>
    /// Indica si el usuario está activo (puede autenticarse).
    /// </summary>
    public bool Activo { get; private set; }

    /// <summary>
    /// Teléfono de contacto (opcional).
    /// </summary>
    public string? Telefono { get; private set; }

    /// <summary>
    /// URL del avatar del usuario (opcional).
    /// </summary>
    public string? AvatarUrl { get; private set; }

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private User()
    {
        // Requerido por EF Core
        NombreCompleto = string.Empty;
        Email = null!;
        PasswordHash = string.Empty;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private User(
        string nombreCompleto,
        Email email,
        string passwordHash,
        RolUser rol)
    {
        NombreCompleto = nombreCompleto;
        Email = email;
        PasswordHash = passwordHash;
        Rol = rol;
        Activo = true; // Por defecto activo
    }

    /// <summary>
    /// Factory method para crear un nuevo usuario.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si el nombre o password hash son inválidos.
    /// </exception>
    public static User Crear(
        string nombreCompleto,
        Email email,
        string passwordHash,
        RolUser rol)
    {
        // Validar nombre completo
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new InvalidValueException(
                "USUARIO_NOMBRE_EMPTY",
                "El nombre completo es requerido");

        if (nombreCompleto.Length < 3)
            throw new InvalidValueException(
                "USUARIO_NOMBRE_TOO_SHORT",
                "El nombre completo debe tener al menos 3 caracteres");

        if (nombreCompleto.Length > 200)
            throw new InvalidValueException(
                "USUARIO_NOMBRE_TOO_LONG",
                "El nombre completo no puede tener más de 200 caracteres");

        // Validar password hash
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new InvalidValueException(
                "USUARIO_PASSWORD_HASH_EMPTY",
                "El hash de contraseña es requerido");

        var usuario = new User(nombreCompleto.Trim(), email, passwordHash, rol);

        // Publicar evento de dominio
        usuario.RaiseDomainEvent(new UserRegistradoEvent(
            usuario.Id,
            usuario.Email.Value,
            usuario.Rol));

        return usuario;
    }

    /// <summary>
    /// Actualiza el nombre completo del usuario.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si el nombre es inválido.
    /// </exception>
    public void ActualizarNombre(string nuevoNombre)
    {
        if (string.IsNullOrWhiteSpace(nuevoNombre))
            throw new InvalidValueException(
                "USUARIO_NOMBRE_EMPTY",
                "El nombre completo es requerido");

        if (nuevoNombre.Length < 3 || nuevoNombre.Length > 200)
            throw new InvalidValueException(
                "USUARIO_NOMBRE_INVALID",
                "El nombre debe tener entre 3 y 200 caracteres");

        NombreCompleto = nuevoNombre.Trim();
    }

    /// <summary>
    /// Actualiza el teléfono del usuario.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si el teléfono es demasiado largo.
    /// </exception>
    public void ActualizarTelefono(string? telefono)
    {
        if (!string.IsNullOrWhiteSpace(telefono) && telefono.Length > 20)
            throw new InvalidValueException(
                "USUARIO_TELEFONO_TOO_LONG",
                "El teléfono no puede tener más de 20 caracteres");

        Telefono = telefono?.Trim();
    }

    /// <summary>
    /// Actualiza el avatar del usuario.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si la URL del avatar es demasiado larga.
    /// </exception>
    public void ActualizarAvatar(string? avatarUrl)
    {
        if (!string.IsNullOrWhiteSpace(avatarUrl) && avatarUrl.Length > 500)
            throw new InvalidValueException(
                "USUARIO_AVATAR_URL_TOO_LONG",
                "La URL del avatar no puede tener más de 500 caracteres");

        AvatarUrl = avatarUrl?.Trim();
    }

    /// <summary>
    /// Cambia el rol del usuario.
    /// </summary>
    /// <remarks>
    /// Reglas de negocio:
    /// - Solo SuperAdmin puede cambiar roles
    /// - No se puede cambiar el rol de SuperAdmin
    /// - No se puede asignar rol SuperAdmin a otros usuarios
    /// </remarks>
    /// <exception cref="BusinessRuleViolationException">
    /// Si se violan las reglas de negocio de cambio de rol.
    /// </exception>
    public void CambiarRol(RolUser nuevoRol, RolUser rolActuante)
    {
        // Regla: Solo SuperAdmin puede cambiar roles
        if (rolActuante != RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "USUARIO_SIN_PERMISOS_CAMBIAR_ROL",
                "Solo SuperAdmin puede cambiar roles de usuarios");

        // Regla: No se puede modificar el rol de SuperAdmin
        if (Rol == RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "USUARIO_NO_MODIFICAR_SUPERADMIN",
                "No se puede cambiar el rol de un SuperAdmin");

        // Regla: No se puede asignar rol SuperAdmin a otros usuarios
        if (nuevoRol == RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "USUARIO_NO_ASIGNAR_SUPERADMIN",
                "No se pueden crear nuevos SuperAdmin");

        var rolAnterior = Rol;
        Rol = nuevoRol;

        RaiseDomainEvent(new UserRolCambiadoEvent(Id, rolAnterior, nuevoRol));
    }

    /// <summary>
    /// Desactiva el usuario (no podrá autenticarse).
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">
    /// Si el usuario ya está desactivado.
    /// </exception>
    public void Desactivar()
    {
        if (!Activo)
            throw new BusinessRuleViolationException(
                "USUARIO_YA_DESACTIVADO",
                "El usuario ya está desactivado");

        Activo = false;

        RaiseDomainEvent(new UserDesactivadoEvent(Id, Email.Value));
    }

    /// <summary>
    /// Reactiva el usuario.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">
    /// Si el usuario ya está activo.
    /// </exception>
    public void Activar()
    {
        if (Activo)
            throw new BusinessRuleViolationException(
                "USUARIO_YA_ACTIVO",
                "El usuario ya está activo");

        Activo = true;

        RaiseDomainEvent(new UserActivadoEvent(Id, Email.Value));
    }

    /// <summary>
    /// Actualiza el hash de contraseña.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si el password hash está vacío.
    /// </exception>
    public void ActualizarPassword(string nuevoPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoPasswordHash))
            throw new InvalidValueException(
                "USUARIO_PASSWORD_HASH_EMPTY",
                "El hash de contraseña es requerido");

        PasswordHash = nuevoPasswordHash;

        RaiseDomainEvent(new UserPasswordCambiadoEvent(Id));
    }

    /// <summary>
    /// Verifica si el usuario tiene un rol específico.
    /// </summary>
    public bool TieneRol(RolUser rol) => Rol == rol;

    /// <summary>
    /// Verifica si el usuario es un profesional técnico.
    /// </summary>
    public bool EsProfesionalTecnico() => Rol == RolUser.ProfesionalTecnico;

    /// <summary>
    /// Verifica si el usuario es un cliente.
    /// </summary>
    public bool EsCliente() => Rol == RolUser.Cliente;

    /// <summary>
    /// Verifica si el usuario es administrador o superior.
    /// </summary>
    public bool EsAdministrador() =>
        Rol == RolUser.SuperAdmin || Rol == RolUser.Administrador;
}
```

**Ejemplo de uso:**

```csharp
try
{
    // 1. Crear Value Object Email
    var email = Email.Create("juan.perez@gmail.com");

    // 2. Crear User
    var usuario = User.Crear(
        nombreCompleto: "Juan Pérez",
        email: email,
        passwordHash: "hash_generado_por_aspnet_identity",
        rol: RolUser.Cliente);

    // 3. Actualizar datos opcionales
    usuario.ActualizarTelefono("0998765432");
    usuario.ActualizarAvatar("https://cdn.dconceptos.com/avatars/juan.jpg");

    // 4. Verificar rol
    if (usuario.EsCliente())
    {
        Console.WriteLine("El usuario puede crear solicitudes");
    }

    // 5. Los eventos se capturan automáticamente
    // UserRegistradoEvent será publicado al guardar
}
catch (InvalidValueException ex)
{
    Console.WriteLine($"Error de validación: {ex.Message}");
}
catch (BusinessRuleViolationException ex)
{
    Console.WriteLine($"Error de regla de negocio: {ex.Message}");
}
```

---

### 2. Value Objects Relacionados

#### Email Value Object

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/ValueObjects/Email.cs`

```csharp
namespace DConceptos.Domain.ValueObjects;

using DConceptos.Domain.Common;
using DConceptos.Domain.Exceptions;
using System.Text.RegularExpressions;

/// <summary>
/// Value Object que representa una dirección de email válida.
/// </summary>
/// <remarks>
/// Validaciones:
/// - No puede estar vacío
/// - Debe tener formato válido (regex)
/// - Se almacena en minúsculas
/// - Máximo 255 caracteres
/// </remarks>
public sealed class Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; private set; }

    /// <summary>
    /// Constructor privado. Usar Email.Create() para instanciar.
    /// </summary>
    private Email(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Factory method para crear un Email válido.
    /// </summary>
    /// <exception cref="InvalidValueException">
    /// Si el email no cumple las validaciones.
    /// </exception>
    public static Email Create(string value)
    {
        // Validar que no esté vacío
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueException(
                "EMAIL_EMPTY",
                "El email no puede estar vacío");

        // Normalizar (trim y lowercase)
        value = value.Trim().ToLowerInvariant();

        // Validar longitud
        if (value.Length > 255)
            throw new InvalidValueException(
                "EMAIL_TOO_LONG",
                "El email no puede tener más de 255 caracteres");

        // Validar formato
        if (!EmailRegex.IsMatch(value))
            throw new InvalidValueException(
                "EMAIL_INVALID_FORMAT",
                $"El email '{value}' no tiene un formato válido");

        return new Email(value);
    }

    /// <summary>
    /// Obtiene la parte local del email (antes del @).
    /// </summary>
    public string GetLocalPart() => Value.Split('@')[0];

    /// <summary>
    /// Obtiene el dominio del email (después del @).
    /// </summary>
    public string GetDomain() => Value.Split('@')[1];

    /// <summary>
    /// Verifica si es un dominio específico.
    /// </summary>
    public bool IsDomain(string domain) =>
        GetDomain().Equals(domain, StringComparison.OrdinalIgnoreCase);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(Email email) => email.Value;
}
```

**Ejemplo de uso:**

```csharp
try
{
    var email = Email.Create("usuario@dconceptos.com");
    Console.WriteLine(email.Value); // "usuario@dconceptos.com"
    Console.WriteLine(email.GetLocalPart()); // "usuario"
    Console.WriteLine(email.GetDomain()); // "dconceptos.com"

    // Email se normaliza automáticamente
    var email1 = Email.Create("  USUARIO@DOMINIO.COM  ");
    var email2 = Email.Create("usuario@dominio.com");
    Console.WriteLine(email1 == email2); // true

    // Validaciones
    var invalido = Email.Create("no-es-un-email"); // ❌ Lanza InvalidValueException
}
catch (InvalidValueException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

---

### 3. Enums Relacionados

#### RolUser Enum

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Enums/RolUser.cs`

```csharp
namespace DConceptos.Domain.Enums;

/// <summary>
/// Roles de usuario en la plataforma DConceptos.
/// </summary>
/// <remarks>
/// Jerarquía de permisos (de mayor a menor):
/// SuperAdmin > Administrador > ProfesionalTecnico > Cliente
///
/// - SuperAdmin: Administrador del sistema completo
/// - Administrador: Gestiona usuarios y configuraciones
/// - ProfesionalTecnico: Arquitectos/Ingenieros que ejecutan proyectos
/// - Cliente: Solicita servicios y aprueba entregables
/// </remarks>
public enum RolUser
{
    /// <summary>
    /// Superadministrador del sistema (acceso total).
    /// </summary>
    SuperAdmin = 1,

    /// <summary>
    /// Administrador de la plataforma.
    /// </summary>
    Administrador = 2,

    /// <summary>
    /// Profesional técnico (arquitecto, ingeniero).
    /// Ejecuta proyectos y obras.
    /// </summary>
    ProfesionalTecnico = 3,

    /// <summary>
    /// Cliente que solicita servicios.
    /// </summary>
    Cliente = 4
}
```

---

### 4. Domain Exceptions

✅ **CÓDIGOS PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Exceptions/`

#### DomainException (Base)

**Archivo:** `DomainException.cs`

```csharp
namespace DConceptos.Domain.Exceptions;

/// <summary>
/// Excepción base para todas las excepciones del dominio.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// Código de error único (ej: "USUARIO_NOMBRE_INVALIDO").
    /// </summary>
    public string ErrorCode { get; }

    protected DomainException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    protected DomainException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}
```

#### InvalidValueException

**Archivo:** `InvalidValueException.cs`

```csharp
namespace DConceptos.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando se violan invariantes de un Value Object o Entity.
/// </summary>
/// <remarks>
/// Ejemplos:
/// - "Email inválido"
/// - "Nombre debe tener entre 3 y 200 caracteres"
/// - "Password hash vacío"
/// </remarks>
public class InvalidValueException : DomainException
{
    public InvalidValueException(string errorCode, string message)
        : base(errorCode, message)
    {
    }

    public InvalidValueException(string errorCode, string message, Exception innerException)
        : base(errorCode, message, innerException)
    {
    }
}
```

#### BusinessRuleViolationException

**Archivo:** `BusinessRuleViolationException.cs`

```csharp
namespace DConceptos.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando se viola una regla de negocio.
/// </summary>
/// <remarks>
/// Ejemplos:
/// - "No se puede cambiar el rol de un SuperAdmin"
/// - "Solo SuperAdmin puede cambiar roles"
/// - "User ya está desactivado"
/// </remarks>
public class BusinessRuleViolationException : DomainException
{
    public BusinessRuleViolationException(string errorCode, string message)
        : base(errorCode, message)
    {
    }

    public BusinessRuleViolationException(string errorCode, string message, Exception innerException)
        : base(errorCode, message, innerException)
    {
    }
}
```

---

### 5. Domain Events

**Ubicación:** `src/Core/DConceptos.Domain/Events/User/`

#### UserRegistradoEvent

**Archivo:** `UserRegistradoEvent.cs`

```csharp
namespace DConceptos.Domain.Events.User;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;

/// <summary>
/// Evento publicado cuando se registra un nuevo usuario.
/// </summary>
public sealed class UserRegistradoEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public RolUser Rol { get; }
    public DateTime OccurredOn { get; }

    public UserRegistradoEvent(Guid usuarioId, string email, RolUser rol)
    {
        UserId = usuarioId;
        Email = email;
        Rol = rol;
        OccurredOn = DateTime.UtcNow;
    }
}
```

#### UserRolCambiadoEvent

**Archivo:** `UserRolCambiadoEvent.cs`

```csharp
namespace DConceptos.Domain.Events.User;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;

/// <summary>
/// Evento publicado cuando cambia el rol de un usuario.
/// </summary>
public sealed class UserRolCambiadoEvent : IDomainEvent
{
    public Guid UserId { get; }
    public RolUser RolAnterior { get; }
    public RolUser RolNuevo { get; }
    public DateTime OccurredOn { get; }

    public UserRolCambiadoEvent(
        Guid usuarioId,
        RolUser rolAnterior,
        RolUser rolNuevo)
    {
        UserId = usuarioId;
        RolAnterior = rolAnterior;
        RolNuevo = rolNuevo;
        OccurredOn = DateTime.UtcNow;
    }
}
```

#### UserDesactivadoEvent

**Archivo:** `UserDesactivadoEvent.cs`

```csharp
namespace DConceptos.Domain.Events.User;

using DConceptos.Domain.Common;

/// <summary>
/// Evento publicado cuando se desactiva un usuario.
/// </summary>
public sealed class UserDesactivadoEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public DateTime OccurredOn { get; }

    public UserDesactivadoEvent(Guid usuarioId, string email)
    {
        UserId = usuarioId;
        Email = email;
        OccurredOn = DateTime.UtcNow;
    }
}
```

#### UserActivadoEvent

**Archivo:** `UserActivadoEvent.cs`

```csharp
namespace DConceptos.Domain.Events.User;

using DConceptos.Domain.Common;

/// <summary>
/// Evento publicado cuando se activa un usuario.
/// </summary>
public sealed class UserActivadoEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public DateTime OccurredOn { get; }

    public UserActivadoEvent(Guid usuarioId, string email)
    {
        UserId = usuarioId;
        Email = email;
        OccurredOn = DateTime.UtcNow;
    }
}
```

#### UserPasswordCambiadoEvent

**Archivo:** `UserPasswordCambiadoEvent.cs`

```csharp
namespace DConceptos.Domain.Events.User;

using DConceptos.Domain.Common;

/// <summary>
/// Evento publicado cuando un usuario cambia su contraseña.
/// </summary>
public sealed class UserPasswordCambiadoEvent : IDomainEvent
{
    public Guid UserId { get; }
    public DateTime OccurredOn { get; }

    public UserPasswordCambiadoEvent(Guid usuarioId)
    {
        UserId = usuarioId;
        OccurredOn = DateTime.UtcNow;
    }
}
```

---

### 6. Repository Interface

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Repositories/IUserRepository.cs`

```csharp
namespace DConceptos.Domain.Repositories;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;

/// <summary>
/// Repositorio para gestionar usuarios.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Obtiene un usuario por su ID.
    /// </summary>
    Task<User?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un usuario por su email.
    /// </summary>
    Task<User?> ObtenerPorEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe un email en el sistema.
    /// </summary>
    Task<bool> ExisteEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene profesionales técnicos disponibles.
    /// </summary>
    Task<List<User>> ObtenerProfesionalesDisponiblesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega un nuevo usuario.
    /// </summary>
    void Agregar(User usuario);

    /// <summary>
    /// Actualiza un usuario existente.
    /// </summary>
    void Actualizar(User usuario);

    /// <summary>
    /// Elimina un usuario.
    /// </summary>
    void Eliminar(User usuario);
}
```

---

## 🎯 APPLICATION LAYER - EXPLICACIÓN DETALLADA

### ¿Qué es el Application Layer y por qué existe?

El **Application Layer** (Capa de Aplicación) es el **orquestador** del sistema. No contiene lógica de negocio (eso está en Domain), sino que **coordina** cómo se ejecutan los casos de uso.

**Analogía del Mundo Real:**

Imagina que el Domain Layer es un chef experto (sabe cocinar). El Application Layer es el maître del restaurante (coordina todo pero no cocina):

```
Cliente (UI) → Maître (Application) → Chef (Domain) → Despensa (Infrastructure)
              "Quiero pasta"      "Prepara pasta"    "Obtén ingredientes"
```

**¿Por qué no poner todo en Domain?**

```csharp
// ❌ MAL: Domain hace TODO (se acopla a todo)
public class User
{
    public void Crear()
    {
        // Valida (OK - es Domain)
        if (email invalid) throw...

        // Guarda en BD (❌ MAL - Domain conoce BD)
        _dbContext.Save(this);

        // Envía email (❌ MAL - Domain conoce SMTP)
        _emailService.Send();

        // Registra log (❌ MAL - Domain conoce logging)
        _logger.Log();
    }
}

// ✅ BIEN: Application orquesta, Domain solo valida
public class CrearUserHandler // Application Layer
{
    public async Task Handle(CrearUserCommand cmd)
    {
        // 1. Domain valida y crea
        var user = User.Crear(cmd.Email, cmd.Nombre); // ✅ Domain puro

        // 2. Application guarda
        await _repository.Add(user); // ✅ Application usa Infrastructure

        // 3. Application envía email
        await _emailService.SendWelcome(user); // ✅ Application coordina

        // 4. Application registra
        _logger.LogUserCreado(user); // ✅ Application maneja efectos
    }
}
```

**Responsabilidades del Application Layer:**

| Responsabilidad          | Descripción                           | Ejemplo                                      |
| ------------------------ | ------------------------------------- | -------------------------------------------- |
| **Orquestación**         | Coordinar flujos de múltiples pasos   | Crear usuario → Enviar email → Registrar log |
| **Validación de Inputs** | Validar datos de entrada del usuario  | Email format, longitud de campos, etc.       |
| **Transacciones**        | Manejar transacciones de BD           | SaveChanges, Rollback                        |
| **Mapping**              | Convertir entre Entities y DTOs       | User → UserDto                               |
| **Autorización**         | Verificar permisos del usuario actual | ¿Puede este usuario crear otro?              |
| **Logging**              | Registrar operaciones                 | "User X creó usuario Y"                      |
| **Manejo de Errores**    | Convertir excepciones en Results      | DomainException → Result.Failure             |

---

### 📐 Arquitectura del Application Layer

```
┌─────────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                            │
│  Controller recibe HTTP Request                                  │
└────────────────────┬────────────────────────────────────────────┘
                     │
                     ├─── Crea Command/Query (objeto con datos)
                     │
                     ├─── await _mediator.Send(command)
                     │
┌────────────────────▼────────────────────────────────────────────┐
│                    APPLICATION LAYER                             │
│                                                                  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  MEDIATR PIPELINE (Patrón Mediator)                      │  │
│  │                                                           │  │
│  │  STEP 1: ValidationBehavior                              │  │
│  │  └─→ FluentValidation valida el command                  │  │
│  │      ├─ Email format correcto?                           │  │
│  │      ├─ Nombre longitud válida?                          │  │
│  │      └─ Rol permitido?                                   │  │
│  │                                                           │  │
│  │  STEP 2: LoggingBehavior (opcional)                      │  │
│  │  └─→ Registra: "Iniciando CrearUserCommand"             │  │
│  │                                                           │  │
│  │  STEP 3: TransactionBehavior (opcional)                  │  │
│  │  └─→ Inicia transacción de BD                           │  │
│  │                                                           │  │
│  │  STEP 4: HANDLER (tu código de negocio)                  │  │
│  │  ┌───────────────────────────────────────────────────┐   │  │
│  │  │ CrearUserCommandHandler                           │   │  │
│  │  │                                                    │   │  │
│  │  │  1. Validaciones de negocio                       │   │  │
│  │  │     └─→ ¿Email ya existe? (consulta BD)           │   │  │
│  │  │                                                    │   │  │
│  │  │  2. Crear Email Value Object                      │   │  │
│  │  │     └─→ Email.Create(request.Email)               │   │  │
│  │  │                                                    │   │  │
│  │  │  3. Llamar a Domain (User.Crear)                  │   │  │
│  │  │     └─→ Domain valida y crea entidad              │   │  │
│  │  │                                                    │   │  │
│  │  │  4. Hashear contraseña (servicio)                 │   │  │
│  │  │     └─→ _passwordHasher.HashPassword()            │   │  │
│  │  │                                                    │   │  │
│  │  │  5. Guardar en BD                                 │   │  │
│  │  │     └─→ _context.Users.Add(user)                  │   │  │
│  │  │     └─→ await _context.SaveChangesAsync()         │   │  │
│  │  │                                                    │   │  │
│  │  │  6. Convertir excepciones en Results              │   │  │
│  │  │     └─→ catch (DomainException) → Result.Failure  │   │  │
│  │  │                                                    │   │  │
│  │  │  7. Retornar Result<Guid>                         │   │  │
│  │  │     └─→ Success(user.Id) o Failure(error)         │   │  │
│  │  └────────────────────────────────────────────────────┘   │  │
│  │                                                           │  │
│  │  STEP 5: TransactionBehavior                             │  │
│  │  └─→ Commit si exitoso, Rollback si falla               │  │
│  │                                                           │  │
│  │  STEP 6: LoggingBehavior                                 │  │
│  │  └─→ Registra: "CrearUserCommand completado"            │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                  │
└────────────────────┬────────────────────────────────────────────┘
                     │
                     ├─── Result<Guid> retorna al Controller
                     │
┌────────────────────▼────────────────────────────────────────────┐
│                    PRESENTATION LAYER                            │
│  Controller convierte Result en HTTP Response                    │
│  └─→ Success: 201 Created                                       │
│  └─→ Failure: 400 BadRequest                                    │
└──────────────────────────────────────────────────────────────────┘
```

---

### 🎭 PATRÓN CQRS (Command Query Responsibility Segregation)

#### ¿Qué es CQRS?

**CQRS** separa las operaciones de **escritura** (Commands) de las de **lectura** (Queries).

```
┌────────────────────────────────────────────┐
│           SIN CQRS (tradicional)            │
├────────────────────────────────────────────┤
│  UserService                               │
│  ├─ CrearUser(datos)                       │
│  ├─ ActualizarUser(id, datos)              │
│  ├─ EliminarUser(id)                       │
│  ├─ ObtenerUser(id)                        │
│  ├─ ListarUsers(filtros)                   │
│  └─ BuscarPorEmail(email)                  │
│                                             │
│  Problema: TODO en una clase gigante       │
└────────────────────────────────────────────┘

┌────────────────────────────────────────────┐
│         CON CQRS (separado)                 │
├────────────────────────────────────────────┤
│  COMMANDS (Escritura - Cambian estado)     │
│  ├─ CrearUserCommand                       │
│  ├─ ActualizarUserCommand                  │
│  └─ EliminarUserCommand                    │
│                                             │
│  QUERIES (Lectura - Solo consultan)        │
│  ├─ ObtenerUserQuery                       │
│  ├─ ListarUsersQuery                       │
│  └─ BuscarPorEmailQuery                    │
│                                             │
│  Ventaja: Separación clara, escalable      │
└────────────────────────────────────────────┘
```

**¿Por qué separar?**

| Aspecto           | Commands                         | Queries                              |
| ----------------- | -------------------------------- | ------------------------------------ |
| **Propósito**     | Modifican datos                  | Solo leen datos                      |
| **Retorno**       | `Result<T>` o `Result`           | `Result<DTO>` o `Result<List<DTO>>`  |
| **Transacciones** | Sí, necesitan transacciones      | No, solo SELECT                      |
| **Validación**    | Validación compleja              | Validación simple                    |
| **Events**        | Publican Domain Events           | Nunca publican eventos               |
| **Optimización**  | Escritura compleja, lenta OK     | Lectura ultra-rápida (caché, vistas) |
| **Ejemplo**       | Crear usuario, aprobar solicitud | Obtener usuario, listar proyectos    |

**Ejemplo práctico:**

```csharp
// COMMAND - Modifica estado del sistema
public record CrearUserCommand(
    string Nombre,
    string Email,
    string Password,
    RolUser Rol
) : IRequest<Result<Guid>>; // ← Retorna ID del nuevo usuario

// QUERY - Solo lee, no modifica
public record ObtenerUserPorIdQuery(
    Guid UserId
) : IRequest<Result<UserDto>>; // ← Retorna DTO de lectura

// USO EN CONTROLLER
[HttpPost]
public async Task<IActionResult> Crear(CrearUserCommand command)
{
    var result = await _mediator.Send(command); // Escribe
    return CreatedAtAction(nameof(Obtener), new { id = result.Value }, result.Value);
}

[HttpGet("{id}")]
public async Task<IActionResult> Obtener(Guid id)
{
    var query = new ObtenerUserPorIdQuery(id);
    var result = await _mediator.Send(query); // Lee
    return Ok(result.Value);
}
```

---

### 🎯 PATRÓN MEDIATOR (MediatR Library)

#### ¿Qué es el Patrón Mediator?

El patrón **Mediator** desacopla el Controller del Handler usando un intermediario (el Mediator).

```
┌──────────────────────────────────────────────────────────────┐
│              SIN MEDIATOR (acoplado)                          │
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  Controller                                                   │
│  ├─ private CrearUserHandler _crearHandler                   │
│  ├─ private ActualizarUserHandler _actualizarHandler         │
│  ├─ private ObtenerUserHandler _obtenerHandler               │
│  └─ private ListarUsersHandler _listarHandler                │
│                                                               │
│  Problema:                                                    │
│  - Controller conoce TODOS los handlers                      │
│  - Constructor gigante con 20+ handlers                      │
│  - Si agrego handler, modifico controller                    │
└──────────────────────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────────────┐
│              CON MEDIATOR (desacoplado)                       │
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  Controller                                                   │
│  └─ private IMediator _mediator  ← UN SOLO SERVICIO         │
│                                                               │
│  _mediator.Send(command/query)   ← ENRUTA AUTOMÁTICAMENTE   │
│                                                               │
│  Ventaja:                                                     │
│  - Controller solo conoce IMediator                          │
│  - Constructor limpio (1 dependencia)                        │
│  - Agregar handlers no afecta controller                     │
│  - MediatR encuentra el handler correcto automáticamente     │
└──────────────────────────────────────────────────────────────┘
```

**¿Cómo funciona MediatR internamente?**

```csharp
// 1. DEFINES UN COMMAND/QUERY
public record CrearUserCommand(...) : IRequest<Result<Guid>>;
                                      ↑
                                 "Esto es una Request
                                  que retorna Result<Guid>"

// 2. DEFINES EL HANDLER que procesa ese command
public class CrearUserHandler
    : IRequestHandler<CrearUserCommand, Result<Guid>>
      ↑                    ↑                    ↑
   "Yo manejo"     "este command"      "y retorno esto"
{
    public async Task<Result<Guid>> Handle(
        CrearUserCommand request,
        CancellationToken cancellationToken)
    {
        // Tu lógica aquí
    }
}

// 3. CONTROLLER ENVÍA A MEDIATR
public class UsersController
{
    private readonly IMediator _mediator;

    [HttpPost]
    public async Task<IActionResult> Crear(CrearUserCommand command)
    {
        // MediatR busca automáticamente:
        // "¿Quién implementa IRequestHandler<CrearUserCommand, Result<Guid>>?"
        // Encuentra CrearUserHandler y lo ejecuta
        var result = await _mediator.Send(command);

        return Ok(result);
    }
}
```

**Flujo interno de MediatR:**

```
Controller
   │
   ├─ _mediator.Send(CrearUserCommand)
   │
   ▼
IMediator (interfaz)
   │
   ▼
Mediator (implementación de MediatR)
   │
   ├─ 1. Busca en ServiceProvider:
   │      "¿Quién implementa IRequestHandler<CrearUserCommand, Result<Guid>>?"
   │
   ├─ 2. Encuentra: CrearUserHandler
   │
   ├─ 3. Ejecuta Pipeline de Behaviors:
   │      a. ValidationBehavior (valida)
   │      b. LoggingBehavior (registra)
   │      c. TransactionBehavior (transacción)
   │
   ├─ 4. Ejecuta: handler.Handle(command)
   │
   ├─ 5. Completa Pipeline:
   │      a. TransactionBehavior (commit/rollback)
   │      b. LoggingBehavior (log resultado)
   │
   └─ 6. Retorna: Result<Guid>
```

---

### 📋 COMMANDS - Operaciones de Escritura

#### ¿Qué es un Command?

Un **Command** es un **objeto inmutable** que representa una **intención del usuario** de **modificar el estado** del sistema.

**Características de un Command:**

| Característica          | Descripción                                    | Ejemplo                                      |
| ----------------------- | ---------------------------------------------- | -------------------------------------------- |
| **Inmutabilidad**       | Se usa `record` para que no se pueda modificar | `public sealed record CrearUserCommand(...)` |
| **Intención clara**     | Nombre en imperativo (verbo)                   | CrearUser, ActualizarPerfil, CambiarRol      |
| **Sin lógica**          | Solo datos, sin métodos                        | Solo propiedades                             |
| **Implementa IRequest** | Indica qué retorna                             | `IRequest<Result<Guid>>`                     |
| **Validation**          | Tiene un Validator separado                    | `CrearUserCommandValidator`                  |

**Anatomía de un Command:**

```csharp
namespace DConceptos.Application.Features.Users.Commands.CrearUser;
         ↑                        ↑          ↑         ↑
    Namespace base          Feature    Tipo    Operación específica

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;
using MediatR;

/// <summary>
/// Command para crear un nuevo usuario.
/// ↑
/// Documentación clara del propósito
/// </summary>
public sealed record CrearUserCommand(
       ↑      ↑
    sealed    record (inmutable)

    string NombreCompleto,     // ← Datos necesarios para crear
    string Email,
    string Password,
    RolUser Rol,
    string? Telefono = null    // ← Opcional (valor por defecto)
) : IRequest<Result<Guid>>;
    ↑         ↑
 Interfaz    Qué retorna (ID del usuario creado)
 de MediatR
```

**¿Por qué usar `record` en lugar de `class`?**

```csharp
// ❌ CON CLASS (mutable)
public class CrearUserCommand
{
    public string Nombre { get; set; } // ← Alguien puede cambiar esto después
}

var command = new CrearUserCommand { Nombre = "Juan" };
command.Nombre = "Pedro"; // ← Cambió sin control (peligroso)

// ✅ CON RECORD (inmutable)
public record CrearUserCommand(string Nombre);

var command = new CrearUserCommand("Juan");
command.Nombre = "Pedro"; // ← ❌ ERROR: No se puede modificar
```

---

### 🎯 VALIDATORS - Validación con FluentValidation

#### ¿Qué es FluentValidation y por qué usarlo?

**FluentValidation** es una librería para validar objetos de forma **declarativa** y **legible**.

**Sin FluentValidation vs Con FluentValidation:**

```csharp
// ❌ SIN FluentValidation (manual, feo, difícil de mantener)
public async Task<Result<Guid>> Handle(CrearUserCommand request)
{
    // Validación manual
    if (string.IsNullOrWhiteSpace(request.NombreCompleto))
        return Result<Guid>.Failure("Nombre requerido");

    if (request.NombreCompleto.Length < 3)
        return Result<Guid>.Failure("Nombre muy corto");

    if (request.NombreCompleto.Length > 200)
        return Result<Guid>.Failure("Nombre muy largo");

    if (string.IsNullOrWhiteSpace(request.Email))
        return Result<Guid>.Failure("Email requerido");

    if (!Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        return Result<Guid>.Failure("Email inválido");

    if (request.Email.Length > 254)
        return Result<Guid>.Failure("Email muy largo");

    // ... 50 líneas más de validación ...

    // Finalmente el código real
    var user = User.Crear(...);
}

// ✅ CON FluentValidation (limpio, separado, reutilizable)
public class CrearUserCommandValidator : AbstractValidator<CrearUserCommand>
{
    public CrearUserCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("Nombre requerido")
            .MinimumLength(3).WithMessage("Nombre muy corto")
            .MaximumLength(200).WithMessage("Nombre muy largo");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email requerido")
            .EmailAddress().WithMessage("Email inválido")
            .MaximumLength(254).WithMessage("Email muy largo");

        // ... validaciones claras y legibles ...
    }
}

// El handler queda LIMPIO
public async Task<Result<Guid>> Handle(CrearUserCommand request)
{
    // ValidationBehavior ya validó automáticamente
    // Si llegó aquí, los datos son válidos

    var user = User.Crear(...); // ← Código de negocio directamente
}
```

**Anatomía de un Validator:**

```csharp
namespace DConceptos.Application.Features.Users.Commands.CrearUser;

using FluentValidation;

public sealed class CrearUserCommandValidator
    : AbstractValidator<CrearUserCommand>
      ↑                  ↑
   Hereda de         Valida este command
   AbstractValidator

{
    public CrearUserCommandValidator()
    {
        // REGLA: El nombre completo
        RuleFor(x => x.NombreCompleto)
        ↑      ↑
     Regla    Propiedad a validar

            .NotEmpty()
             ↑
            Validador (no puede estar vacío)

            .WithMessage("El nombre completo es requerido")
             ↑
            Mensaje si falla

            .MinimumLength(3)
             ↑
            Encadenamiento de validaciones

            .WithMessage("El nombre debe tener al menos 3 caracteres")

            .MaximumLength(200)

            .WithMessage("El nombre no puede exceder 200 caracteres");

        // REGLA: El email
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email es inválido")
             ↑
            Validator específico para emails (usa regex internamente)

            .MaximumLength(254).WithMessage("El email no puede exceder 254 caracteres");

        // REGLA: El password
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres");

        // REGLA: El rol
        RuleFor(x => x.Rol)
            .IsInEnum().WithMessage("El rol especificado no es válido")
             ↑
            Valida que el valor exista en el enum

            .NotEqual(RolUser.SuperAdmin)
             ↑
            Validación custom: No permitir SuperAdmin

            .WithMessage("No se pueden crear usuarios SuperAdmin");

        // REGLA CONDICIONAL: El teléfono (solo si se proporciona)
        RuleFor(x => x.Telefono)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));
             ↑
            Solo se valida si el teléfono no es null/vacío
    }
}
```

**¿Cómo se ejecuta automáticamente?**

```csharp
// 1. REGISTRAS FLUENTVALIDATION EN STARTUP
builder.Services.AddValidatorsFromAssembly(typeof(CrearUserCommandValidator).Assembly);
                 ↑
          Escanea y registra TODOS los validators automáticamente

// 2. REGISTRAS UN BEHAVIOR DE MEDIATR
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public async Task<TResponse> Handle(...)
    {
        // Antes de ejecutar el handler
        var failures = _validators
            .Select(v => v.Validate(request)) // ← Ejecuta todos los validators
            .SelectMany(result => result.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Any())
            throw new ValidationException(failures); // ← Detiene el flujo si hay errores

        // Si no hay errores, continúa al handler
        return await next();
    }
}

// 3. MEDIATR PIPELINE
Controller.Send(command)
    └─→ ValidationBehavior (valida)
        └─→ Si OK: CrearUserHandler (ejecuta)
        └─→ Si ERROR: Lanza ValidationException
```

---

### 🔨 HANDLERS - La Lógica de Orquestación

#### ¿Qué es un Handler?

Un **Handler** es la clase que **procesa** un Command o Query. Es donde vive la **lógica de orquestación** del Application Layer.

**Responsabilidades de un Handler:**

| Responsabilidad               | Descripción                         | Ejemplo                                    |
| ----------------------------- | ----------------------------------- | ------------------------------------------ |
| **Consultar Repository**      | Obtener datos de BD si es necesario | `await _context.Users.AnyAsync(...)`       |
| **Crear Value Objects**       | Instanciar VOs del Domain           | `var email = Email.Create(request.Email)`  |
| **Llamar a Domain**           | Ejecutar métodos del Domain puro    | `var user = User.Crear(...)`               |
| **Usar Servicios**            | Servicios de Infrastructure         | `_passwordHasher.HashPassword(...)`        |
| **Guardar cambios**           | Persistir en BD                     | `await _context.SaveChangesAsync()`        |
| **Manejar Domain Exceptions** | Convertir excepciones en Results    | `catch (DomainException) → Result.Failure` |
| **Retornar Result**           | Retornar éxito o fallo              | `return Result<Guid>.Success(user.Id)`     |

---

### 1. Commands

#### CrearUserCommand

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/CrearUser/CrearUserCommand.cs`

```csharp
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

#### CrearUserCommandValidator

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/CrearUser/CrearUserCommandValidator.cs`

```csharp
namespace DConceptos.Application.Features.Users.Commands.CrearUser;

using FluentValidation;
using DConceptos.Domain.Enums;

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

#### CrearUserCommandHandler

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/CrearUser/CrearUserCommandHandler.cs`

```csharp
namespace DConceptos.Application.Features.Users.Commands.CrearUser;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DConceptos_APK.Application.Features.Users.Commands.CreateUser;

/// <summary>
/// Handler para crear un nuevo usuario en el sistema.
/// </summary>
public sealed class CreateUserCommandHandler :
    IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService; // ✅ IPasswordService (sin genérico)

    public CreateUserCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService) // ✅ IPasswordService
    {
        _context = context;
        _passwordService = passwordService; // ✅ Nombre consistente
    }

    public async Task<Result<Guid>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Crear Email value object
            var email = Email.Create(request.Email);

            // 2. Verificar que el email no exista
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.Value == email.Value, cancellationToken);

            if (emailExists)
                return Result<Guid>.Failure(
                    Error.Conflict("USER_EMAIL_DUPLICATE",
                        "Ya existe un usuario con este email"));

            // 3. Crear usuario (sin password aún)
            var user = User.Create(
                request.CompleteName,
                email,
                request.Rol,
                request.Telefono);

            // 4. ✅ Hashear contraseña usando IPasswordService
            var hashedPassword = _passwordService.HashPassword(user, request.Password);
            user.SetPasswordHash(hashedPassword); // Método en la entidad User

            // 5. Guardar en base de datos
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // 6. Domain events se publican automáticamente

            return Result<Guid>.Success(user.Id);
        }
        catch (InvalidValueException ex)
        {
            // Capturar excepciones de Value Objects
            return Result<Guid>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            // Capturar excepciones de reglas de negocio
            return Result<Guid>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            // Capturar otras excepciones del dominio
            return Result<Guid>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 📖 QUERIES - Operaciones de Lectura

#### ¿Qué es una Query?

Una **Query** es un **objeto inmutable** que representa una **solicitud de datos** sin modificar el estado del sistema.

**Diferencias clave entre Commands y Queries:**

```csharp
// COMMAND - Modifica estado
public record CrearUserCommand(...)
    : IRequest<Result<Guid>>;  // ← Retorna ID del creado
    ↑
 Cambiaestado, necesita transacción

// QUERY - Solo lee datos
public record ObtenerUserPorIdQuery(Guid UserId)
    : IRequest<Result<UserDto>>;  // ← Retorna DTO (solo lectura)
    ↑
 No cambia nada, no necesita transacción
```

**¿Por qué separar las lecturas?**

| Razón                 | Descripción                                 | Ejemplo                                  |
| --------------------- | ------------------------------------------- | ---------------------------------------- |
| **Optimización**      | Lecturas pueden ser ultra-rápidas con caché | Listar usuarios → caché Redis 1ms        |
| **Sin transacciones** | No necesitas BEGIN/COMMIT                   | Solo SELECT, más rápido                  |
| **No tracking**       | EF Core no rastrea cambios (más rápido)     | `AsNoTracking()`                         |
| **Proyecciones**      | Traes solo las columnas que necesitas       | `Select(u => new { u.Nombre, u.Email })` |
| **Vistas/Procedures** | Puedes usar vistas SQL optimizadas          | `FROM vw_usuarios_activos`               |
| **Escalabilidad**     | Puedes leer de réplicas de BD               | Master (write), Slave (read)             |

**Anatomía de una Query:**

```csharp
namespace DConceptos.Application.Features.Users.Queries.ObtenerUserPorId;
                                                ↑           ↑
                                           Queries     Operación

using DConceptos.Application.DTOs;
using DConceptos.Domain.Common;
using MediatR;

/// <summary>
/// Query para obtener un usuario por su ID.
/// ↑
/// Describe claramente QUÉ datos busca
/// </summary>
public sealed record ObtenerUserPorIdQuery(
       ↑      ↑
    sealed   record (inmutable)

    Guid UserId  // ← Parámetros de búsqueda (qué necesito para encontrar el dato)

) : IRequest<Result<UserDto>>;
             ↑            ↑
        Retorna    DTO (nunca entidad de dominio)
```

**¿Por qué retornar DTOs en lugar de Entities?**

```csharp
// ❌ MAL: Query retorna entidad de dominio
public record ObtenerUserQuery(Guid Id)
    : IRequest<Result<User>>;  // ← User es la entidad del Domain
    ↑
 PROBLEMA: Expone toda la estructura interna del Domain

// Controller
public async Task<IActionResult> Obtener(Guid id)
{
    var result = await _mediator.Send(new ObtenerUserQuery(id));
    return Ok(result.Value);  // ← Envía User completo con todo
}

// JSON Response expone TODO:
{
    "id": "...",
    "email": { "value": "..." },  // ← Value Object expuesto
    "passwordHash": "...",        // ← ❌ SEGURIDAD: Password en JSON!
    "_domainEvents": [],          // ← ❌ Detalles internos expuestos
    "fechaCreacion": "..."
}

// ✅ BIEN: Query retorna DTO
public record ObtenerUserQuery(Guid Id)
    : IRequest<Result<UserDto>>;  // ← UserDto diseñado para API

// Controller
public async Task<IActionResult> Obtener(Guid id)
{
    var result = await _mediator.Send(new ObtenerUserQuery(id));
    return Ok(result.Value);  // ← Envía solo lo necesario
}

// JSON Response limpio y seguro:
{
    "id": "...",
    "nombreCompleto": "...",
    "email": "usuario@ejemplo.com",  // ← String directo (no VO)
    "rol": "Cliente",
    "activo": true,
    "fechaCreacion": "2024-01-01"
}
// ✅ No expone password, DomainEvents, ni detalles internos
```

**Anatomía de un Query Handler:**

```csharp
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
      ↑                     ↑                        ↑
   Implementa       Query que maneja         Retorna DTO
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
                     ↑
                AutoMapper para convertir Entity → DTO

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
        // PASO 1: Buscar el usuario
        var user = await _context.Users
                   ↑
              DbSet<User> del contexto

            .AsNoTracking()
             ↑
            ⭐ IMPORTANTE: Le dice a EF Core que NO rastree cambios
            Más rápido porque no crea snapshots en memoria

            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
             ↑                   ↑
        Devuelve null      Condición WHERE
        si no encuentra

        // PASO 2: Validar que exista
        if (user == null)
            return Result<UserDto>.Failure(Error.NotFound(
                   ↑
              Return temprano con error 404

                "USER_NO_ENCONTRADO",
                $"No se encontró el usuario con ID {request.UserId}"));

        // PASO 3: Mapear Entity → DTO
        var userDto = _mapper.Map<UserDto>(user);
                      ↑       ↑
                   Mapper   De User a UserDto

        // AutoMapper convierte:
        // - user.Email.Value → userDto.Email (string)
        // - user.Rol (enum) → userDto.Rol (enum)
        // - user.NombreCompleto → userDto.NombreCompleto (igual)

        // PASO 4: Retornar éxito con el DTO
        return Result<UserDto>.Success(userDto);
    }
}
```

**Query vs Command en el flujo:**

```
┌──────────────────────────────────────────────────────────────┐
│                      COMMAND FLOW                             │
├──────────────────────────────────────────────────────────────┤
│  Controller                                                   │
│  └─→ Send(CrearUserCommand)                                  │
│                                                               │
│  MediatR Pipeline                                             │
│  ├─→ ValidationBehavior (valida input)                       │
│  ├─→ TransactionBehavior (BEGIN TRANSACTION)                 │
│  └─→ CrearUserHandler                                        │
│      ├─→ Crea Value Objects                                  │
│      ├─→ Crea Entity (Domain)                                │
│      ├─→ _context.Users.Add(user)                            │
│      ├─→ _context.SaveChangesAsync() ← INSERT SQL            │
│      └─→ return Result.Success(id)                           │
│  ├─→ TransactionBehavior (COMMIT)                            │
│  └─→ LoggingBehavior (registra operación)                    │
│                                                               │
│  Controller                                                   │
│  └─→ Retorna 201 Created                                     │
└──────────────────────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────────────┐
│                      QUERY FLOW                               │
├──────────────────────────────────────────────────────────────┤
│  Controller                                                   │
│  └─→ Send(ObtenerUserPorIdQuery)                             │
│                                                               │
│  MediatR Pipeline                                             │
│  ├─→ NO ValidationBehavior (no necesita validación compleja) │
│  ├─→ NO TransactionBehavior (solo lectura)                   │
│  └─→ ObtenerUserPorIdQueryHandler                            │
│      ├─→ _context.Users.AsNoTracking()  ← SELECT SQL         │
│      ├─→ .FirstOrDefaultAsync(...)                           │
│      ├─→ _mapper.Map<UserDto>(user)                          │
│      └─→ return Result.Success(dto)                          │
│  ├─→ CachingBehavior (opcional: guarda en caché)             │
│  └─→ LoggingBehavior (opcional: registra acceso)             │
│                                                               │
│  Controller                                                   │
│  └─→ Retorna 200 OK con DTO                                  │
└──────────────────────────────────────────────────────────────┘
```

**Optimizaciones comunes en Queries:**

```csharp
// OPTIMIZACIÓN 1: AsNoTracking (más rápido)
var user = await _context.Users
    .AsNoTracking()  // ← EF Core no crea snapshot, ahorra memoria
    .FirstOrDefaultAsync(u => u.Id == id);

// OPTIMIZACIÓN 2: Proyecciones (solo columnas necesarias)
var userDto = await _context.Users
    .Where(u => u.Id == id)
    .Select(u => new UserDto  // ← SELECT específico (no trae todo)
    {
        Id = u.Id,
        NombreCompleto = u.NombreCompleto,
        Email = u.Email.Value,
        // No trae PasswordHash ni DomainEvents
    })
    .FirstOrDefaultAsync();

// OPTIMIZACIÓN 3: Caché (ultra rápido)
public async Task<Result<UserDto>> Handle(ObtenerUserPorIdQuery request, ...)
{
    var cacheKey = $"user:{request.UserId}";

    // Intenta obtener del caché primero
    var cached = await _cache.GetAsync<UserDto>(cacheKey);
    if (cached != null)
        return Result<UserDto>.Success(cached);  // ← 1ms desde caché

    // Si no está en caché, consulta BD
    var user = await _context.Users.FindAsync(request.UserId);
    var dto = _mapper.Map<UserDto>(user);

    // Guarda en caché
    await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5));

    return Result<UserDto>.Success(dto);  // ← 50ms desde BD
}
```

---

### 2. Queries

#### ObtenerUserPorIdQuery

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/ObtenerUserPorId/ObtenerUserPorIdQuery.cs`

```csharp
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

#### ObtenerUserPorIdQueryHandler

**Ubicación:** `src/Application/DConceptos.Application/Features/Users/Queries/ObtenerUserPorId/ObtenerUserPorIdQueryHandler.cs`

```csharp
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
                "USUARIO_NO_ENCONTRADO",
                $"No se encontró el usuario con ID {request.UserId}"));

        // Mapear a DTO
        var usuarioDto = _mapper.Map<UserDto>(usuario);

        return Result<UserDto>.Success(usuarioDto);
    }
}
```

---

### 📦 DTOs (Data Transfer Objects) - Contratos de API

#### ¿Qué es un DTO y por qué NO exponer Entities directamente?

Un **DTO** (Data Transfer Object) es un **objeto simple** diseñado específicamente para **transferir datos** entre el Application Layer y el Presentation Layer (API).

**¿Por qué NO hacer esto?**

```csharp
// ❌ MAL: Controller retorna Entity directamente
[HttpGet("{id}")]
public async Task<IActionResult> Obtener(Guid id)
{
    var user = await _context.Users.FindAsync(id);
    return Ok(user);  // ← ❌ Expone la entidad del Domain
}

// JSON Response PROBLEMÁTICO:
{
    "id": "123...",
    "nombreCompleto": "Juan Pérez",
    "email": {              // ← ❌ Email es Value Object, se serializa como objeto
        "value": "juan@ejemplo.com"
    },
    "passwordHash": "$2a$11$...",  // ← ❌ CRÍTICO: Password hasheado en respuesta
    "_domainEvents": [],    // ← ❌ Detalles internos del Domain
    "activo": true,
    "fechaCreacion": "2024-01-01T00:00:00",
    "fechaModificacion": null
}

// PROBLEMAS:
// 1. SEGURIDAD: Expone passwordHash
// 2. ACOPLAMIENTO: Si cambias Email VO, rompes la API
// 3. COMPLEJIDAD: Cliente tiene que saber estructura interna
// 4. CONTRATO INESTABLE: Cambios en Domain rompen clientes
```

**✅ CORRECTO: Usar DTOs**

```csharp
// DTO diseñado para API
public sealed record UserDto
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;  // ← String directo, no VO
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime FechaCreacion { get; init; }
    // ✅ NO incluye: passwordHash, domainEvents, fechaModificacion
}

// Query Handler usa DTO
public async Task<Result<UserDto>> Handle(ObtenerUserPorIdQuery request, ...)
{
    var user = await _context.Users.FindAsync(request.UserId);
    var dto = _mapper.Map<UserDto>(user);  // ← Convierte Entity → DTO
    return Result<UserDto>.Success(dto);
}

// Controller retorna DTO
[HttpGet("{id}")]
public async Task<IActionResult> Obtener(Guid id)
{
    var result = await _mediator.Send(new ObtenerUserPorIdQuery(id));
    return Ok(result.Value);  // ← Retorna UserDto
}

// JSON Response LIMPIO:
{
    "id": "123...",
    "nombreCompleto": "Juan Pérez",
    "email": "juan@ejemplo.com",  // ← String simple, no objeto
    "rol": "Cliente",
    "activo": true,
    "telefono": "+52 123 456 7890",
    "avatarUrl": "https://...",
    "fechaCreacion": "2024-01-01T00:00:00"
}

// VENTAJAS:
// 1. ✅ SEGURIDAD: No expone password
// 2. ✅ DESACOPLAMIENTO: Cambios en Domain no rompen API
// 3. ✅ SIMPLICIDAD: Cliente recibe JSON plano
// 4. ✅ CONTRATO ESTABLE: Control total sobre lo que expones
```

**Anatomía de un DTO:**

```csharp
namespace DConceptos.Application.DTOs;
         ↑
    DTOs viven en Application Layer (no en Domain ni Infrastructure)

using DConceptos.Domain.Enums;

/// <summary>
/// DTO para transferir información de usuario.
/// Representa el contrato de la API REST.
/// ↑
/// Documentar claramente el propósito
/// </summary>
public sealed record UserDto
       ↑      ↑
    sealed   record (inmutable, comparación por valor)
{
    public Guid Id { get; init; }
                     ↑
                  init (solo se puede asignar en constructor o inicializador)

    public string NombreCompleto { get; init; } = string.Empty;
                                                   ↑
                                              Valor por defecto (evita nulls)

    public string Email { get; init; } = string.Empty;
    ↑      ↑
 string  NO es Email VO, es string simple para serialización JSON

    public RolUser Rol { get; init; }
    ↑
 Enums se pueden usar en DTOs porque se serializan bien a JSON

    public bool Activo { get; init; }

    public string? Telefono { get; init; }
           ↑       ↑
       Nullable  Campo opcional

    public string? AvatarUrl { get; init; }

    public DateTime FechaCreacion { get; init; }

    // ❌ NO INCLUIR:
    // - PasswordHash (seguridad)
    // - DomainEvents (detalles internos)
    // - Value Objects complejos (simplificar a primitivos)
    // - Navegaciones EF Core (evitar lazy loading accidental)
}
```

**Cuándo crear múltiples DTOs para la misma entidad:**

```csharp
// DTO 1: Para listar (menos datos)
public sealed record UserListDto  // ← Para GET /api/users (lista)
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    // Solo datos esenciales para mostrar en lista
}

// DTO 2: Para detalle (más datos)
public sealed record UserDetailDto  // ← Para GET /api/users/{id} (detalle)
{
    public Guid Id { get; init; }
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public bool Activo { get; init; }
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    public DateTime FechaCreacion { get; init; }
    public DateTime? FechaUltimoAcceso { get; init; }
    // Información completa del usuario
}

// DTO 3: Para crear (datos de entrada)
public sealed record CreateUserDto  // ← Para POST /api/users (crear)
{
    public string NombreCompleto { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public RolUser Rol { get; init; }
    public string? Telefono { get; init; }
    // Solo datos necesarios para crear
}

// DTO 4: Para actualizar (datos de entrada)
public sealed record UpdateUserDto  // ← Para PUT /api/users/{id} (actualizar)
{
    public string NombreCompleto { get; init; } = string.Empty;
    public string? Telefono { get; init; }
    public string? AvatarUrl { get; init; }
    // Solo campos actualizables (no incluye email ni rol)
}
```

---

### 🔄 AUTOMAPPER - Mapeo Automático Entity ↔ DTO

#### ¿Qué es AutoMapper y por qué usarlo?

**AutoMapper** es una librería que **automatiza** la conversión entre objetos (Entity → DTO).

**Sin AutoMapper vs Con AutoMapper:**

```csharp
// ❌ SIN AutoMapper (manual, tedioso, propenso a errores)
public async Task<Result<UserDto>> Handle(ObtenerUserPorIdQuery request, ...)
{
    var user = await _context.Users.FindAsync(request.UserId);

    // Mapeo MANUAL (mucho código)
    var dto = new UserDto
    {
        Id = user.Id,
        NombreCompleto = user.NombreCompleto,
        Email = user.Email.Value,  // ← Extraer Value del VO
        Rol = user.Rol,
        Activo = user.Activo,
        Telefono = user.Telefono,
        AvatarUrl = user.AvatarUrl,
        FechaCreacion = user.FechaCreacion
    };
    // ↑ Si agregamos campo, debemos actualizarlo aquí (fácil olvidar)

    return Result<UserDto>.Success(dto);
}

// ✅ CON AutoMapper (automático, limpio, menos código)
public async Task<Result<UserDto>> Handle(ObtenerUserPorIdQuery request, ...)
{
    var user = await _context.Users.FindAsync(request.UserId);

    // Mapeo AUTOMÁTICO (una línea)
    var dto = _mapper.Map<UserDto>(user);
    ↑         ↑        ↑           ↑
 Variable  Mapper   A qué     Desde qué
                    tipo      objeto

    return Result<UserDto>.Success(dto);
}
```

**¿Cómo funciona AutoMapper?**

```
┌──────────────────────────────────────────────────────────────┐
│  PASO 1: CONFIGURACIÓN (MappingProfile)                      │
├──────────────────────────────────────────────────────────────┤
│  public class MappingProfile : Profile                       │
│  {                                                            │
│      public MappingProfile()                                 │
│      {                                                        │
│          CreateMap<User, UserDto>()  // ← Define mapeo      │
│              .ForMember(dest => dest.Email,                  │
│                  opt => opt.MapFrom(src => src.Email.Value));│
│      }                                                        │
│  }                                                            │
│                                                               │
│  Instrucciones:                                               │
│  - Mapea User.Id → UserDto.Id (automático por nombre)       │
│  - Mapea User.NombreCompleto → UserDto.NombreCompleto       │
│  - Mapea User.Email.Value → UserDto.Email (custom)          │
│  - Mapea User.Rol → UserDto.Rol (automático)                │
│  - ... etc                                                    │
└──────────────────────────────────────────────────────────────┘
                         │
                         ▼
┌──────────────────────────────────────────────────────────────┐
│  PASO 2: REGISTRO (Startup/Program.cs)                       │
├──────────────────────────────────────────────────────────────┤
│  builder.Services.AddAutoMapper(                             │
│      typeof(MappingProfile).Assembly);                       │
│      ↑                                                        │
│  AutoMapper escanea el assembly y registra todos los         │
│  Profiles que encuentra                                      │
└──────────────────────────────────────────────────────────────┘
                         │
                         ▼
┌──────────────────────────────────────────────────────────────┐
│  PASO 3: USO (Handler)                                        │
├──────────────────────────────────────────────────────────────┤
│  public class ObtenerUserPorIdQueryHandler                   │
│  {                                                            │
│      private readonly IMapper _mapper;  // ← Inyectado       │
│                                                               │
│      public async Task<Result<UserDto>> Handle(...)          │
│      {                                                        │
│          var user = await _context.Users.FindAsync(id);      │
│                                                               │
│          var dto = _mapper.Map<UserDto>(user);               │
│          ↑                                                    │
│          AutoMapper usa el Profile para convertir            │
│                                                               │
│          return Result<UserDto>.Success(dto);                │
│      }                                                        │
│  }                                                            │
└──────────────────────────────────────────────────────────────┘
```

**Anatomía de un MappingProfile:**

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
       ↑                      ↑
    Tu clase           Hereda de Profile (AutoMapper)
{
    public MappingProfile()
    {
        // MAPEO 1: User → UserDto
        CreateMap<User, UserDto>()
        ↑         ↑     ↑
      Método    Desde  Hacia

            // Mapeos automáticos por convención de nombre:
            // User.Id → UserDto.Id (mismo nombre y tipo compatible)
            // User.NombreCompleto → UserDto.NombreCompleto
            // User.Rol → UserDto.Rol
            // User.Activo → UserDto.Activo
            // etc.

            // Mapeo CUSTOM: Value Object → String
            .ForMember(dest => dest.Email,
                       ↑           ↑
                    Destino    Propiedad en UserDto

                opt => opt.MapFrom(src => src.Email.Value));
                ↑      ↑           ↑           ↑      ↑
             Options Cómo        Fuente      User   Email VO
                     mapear                          .Value

        // ¿Por qué custom para Email?
        // - User.Email es de tipo Email (Value Object)
        // - UserDto.Email es de tipo string
        // - AutoMapper no sabe cómo convertir Email → string
        // - Le decimos: "usa Email.Value para obtener el string"

        // MAPEO 2: User → UserListDto (para listas)
        CreateMap<User, UserListDto>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value));

        // MAPEO 3: CreateUserDto → CrearUserCommand (opcional)
        CreateMap<CreateUserDto, CrearUserCommand>();

        // Agregar otros mapeos según necesidad...
    }
}
```

**Mapeos avanzados:**

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // MAPEO CON CONDICIÓN
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.AvatarUrl,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.AvatarUrl)
                        ? "https://default-avatar.png"  // ← Valor por defecto
                        : src.AvatarUrl));

        // MAPEO IGNORANDO CAMPOS
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.FechaCreacion,
                opt => opt.Ignore());  // ← No mapear este campo
                ↑
            Útil cuando quieres manejar ese campo manualmente

        // MAPEO CON CONVERSIÓN DE TIPO
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.FechaCreacion,
                opt => opt.MapFrom(src => src.FechaCreacion.ToLocalTime()));
                ↑
            Convierte UTC a Local Time

        // MAPEO INVERSO (DTO → Entity) - RARO, GENERALMENTE EVITAR
        CreateMap<UserDto, User>()
            .ReverseMap();  // ← Crea mapeo bidireccional
            ↑
         CUIDADO: Generalmente NO queremos mapear DTO → Entity
         porque el Entity debe crearse con sus factory methods
    }
}
```

**¿Cuándo usar AutoMapper y cuándo no?**

| Escenario                        | ¿Usar AutoMapper? | Razón                                 |
| -------------------------------- | ----------------- | ------------------------------------- |
| Entity → DTO (Query)             | ✅ SÍ             | Simplifica mapeo de lectura           |
| Entity → ListDTO (muchos campos) | ✅ SÍ             | Evita código repetitivo               |
| DTO → Command                    | ✅ SÍ (opcional)  | Puede simplificar controllers         |
| DTO → Entity                     | ❌ NO             | Entities se crean con factory methods |
| Mapeos muy complejos             | ❌ NO             | Mapeo manual más claro                |
| Solo 2-3 campos                  | ❌ NO             | Manual es más simple                  |

**Validación de Profiles en Tests:**

```csharp
// Test para asegurar que los mapeos están correctos
public class MappingProfileTests
{
    [Fact]
    public void MappingProfile_ShouldBeValid()
    {
        // Arrange
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        // Act & Assert
        configuration.AssertConfigurationIsValid();
        ↑
     Lanza excepción si hay mapeos mal configurados
     (ej: falta un ForMember para un tipo incompatible)
    }

    [Fact]
    public void UserToUserDto_ShouldMapCorrectly()
    {
        // Arrange
        var mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        }).CreateMapper();

        var user = User.Crear(
            "Juan Pérez",
            Email.Create("juan@ejemplo.com"),
            "hash",
            RolUser.Cliente);

        // Act
        var dto = mapper.Map<UserDto>(user);

        // Assert
        Assert.Equal(user.Id, dto.Id);
        Assert.Equal(user.NombreCompleto, dto.NombreCompleto);
        Assert.Equal(user.Email.Value, dto.Email);  // ← Verifica mapeo custom
        Assert.Equal(user.Rol, dto.Rol);
    }
}
```

---

### 3. DTOs

#### UserDto

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DTOs/UserDto.cs`

```csharp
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
```

---

### ⚙️ PIPELINE BEHAVIORS - Interceptores de MediatR

#### ¿Qué son los Pipeline Behaviors?

Los **Pipeline Behaviors** son **interceptores** que se ejecutan **antes y después** de cada Handler. Son como middleware en ASP.NET Core pero para MediatR.

**Flujo completo con Behaviors:**

```
Controller
   │
   ├─ _mediator.Send(command)
   │
   ▼
┌────────────────────────────────────────────────────────────┐
│  MEDIATR PIPELINE                                          │
├────────────────────────────────────────────────────────────┤
│                                                             │
│  ┌───────────────────────────────────────────────────┐    │
│  │  BEHAVIOR 1: ValidationBehavior                   │    │
│  │  ├─ ANTES: Valida el command con FluentValidation │    │
│  │  │  ├─ Si inválido: throw ValidationException    │    │
│  │  │  └─ Si válido: continúa                        │    │
│  │  │                                                 │    │
│  │  ▼  next() ─────────────────────────────────┐     │    │
│  └──────────────────────────────────────────────│─────┘    │
│                                                 │           │
│  ┌──────────────────────────────────────────────▼──────┐   │
│  │  BEHAVIOR 2: LoggingBehavior                       │   │
│  │  ├─ ANTES: Log "Ejecutando CrearUserCommand"      │   │
│  │  │                                                 │   │
│  │  ▼  next() ──────────────────────────────────┐    │   │
│  └───────────────────────────────────────────────│────┘   │
│                                                  │         │
│  ┌──────────────────────────────────────────────▼──────┐  │
│  │  BEHAVIOR 3: TransactionBehavior                   │  │
│  │  ├─ ANTES: BEGIN TRANSACTION                       │  │
│  │  │                                                  │  │
│  │  ▼  next() ────────────────────────────────────┐   │  │
│  └─────────────────────────────────────────────────│───┘  │
│                                                     │      │
│  ┌──────────────────────────────────────────────────▼──┐  │
│  │  HANDLER: CrearUserCommandHandler                  │  │
│  │  ├─ Ejecuta lógica de negocio                      │  │
│  │  └─ Retorna Result<Guid>                           │  │
│  └──────────────────────────────────────────────────┬──┘  │
│                                                      │     │
│  ┌──────────────────────────────────────────────────▼──┐  │
│  │  BEHAVIOR 3: TransactionBehavior (regresando)      │  │
│  │  └─ DESPUÉS: COMMIT (si exitoso) o ROLLBACK (si no)│  │
│  └──────────────────────────────────────────────────┬──┘  │
│                                                      │     │
│  ┌──────────────────────────────────────────────────▼──┐  │
│  │  BEHAVIOR 2: LoggingBehavior (regresando)          │  │
│  │  └─ DESPUÉS: Log "CrearUserCommand completado"    │  │
│  └──────────────────────────────────────────────────┬──┘  │
│                                                      │     │
│  ┌──────────────────────────────────────────────────▼──┐  │
│  │  BEHAVIOR 1: ValidationBehavior (regresando)       │  │
│  │  └─ DESPUÉS: (nada, ya validó antes)               │  │
│  └──────────────────────────────────────────────────┬──┘  │
│                                                       │    │
└───────────────────────────────────────────────────────┼────┘
                                                        │
                                                        ▼
                                                Result<Guid>
                                                        │
                                                        ▼
                                                   Controller
```

---

#### 1. ValidationBehavior - Validación Automática

**Propósito:** Ejecutar todos los validators de FluentValidation **antes** del Handler.

```csharp
namespace DConceptos.Application.Common.Behaviors;

using FluentValidation;
using MediatR;

/// <summary>
/// Behavior para validar commands/queries usando FluentValidation.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
      ↑                ↑          ↑
   Interfaz de      Request    Response
   MediatR          (Command)  (Result<T>)

    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
                     ↑
                Inyecta TODOS los validators del request

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,  // ← Función para llamar siguiente
        CancellationToken cancellationToken)
    {
        // PASO 1: Verificar si hay validators
        if (!_validators.Any())
        {
            // No hay validators, continuar directamente
            return await next();
            ↑
         Llama al siguiente behavior o al handler
        }

        // PASO 2: Ejecutar TODOS los validators
        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            ↑
         Ejecuta todos en paralelo

        // PASO 3: Recolectar errores
        var failures = validationResults
            .Where(r => !r.IsValid)  // ← Solo los que fallaron
            .SelectMany(r => r.Errors)  // ← Todos los errores
            .Where(f => f != null)
            .ToList();

        // PASO 4: Si hay errores, lanzar excepción
        if (failures.Any())
        {
            throw new ValidationException(failures);
            ↑
         El controller captura esta excepción y retorna 400 BadRequest
        }

        // PASO 5: Si no hay errores, continuar al handler
        return await next();
    }
}
```

**Registro en Program.cs:**

```csharp
// Registrar el behavior
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));
    ↑                          ↑
 Tipo genérico          Implementación

// Registrar validators de FluentValidation
builder.Services.AddValidatorsFromAssembly(
    typeof(CrearUserCommandValidator).Assembly);
    ↑
 Busca todos los AbstractValidator<T> en el assembly
```

---

#### 2. LoggingBehavior - Auditoría y Logging

**Propósito:** Registrar **qué commands/queries se ejecutan** y **cuánto tardan**.

```csharp
namespace DConceptos.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

/// <summary>
/// Behavior para registrar la ejecución de commands/queries.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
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
        ↑
     Obtiene el nombre del command/query

        // LOG ANTES: Iniciando ejecución
        _logger.LogInformation(
            "Iniciando {RequestName} con datos: {@Request}",
            requestName,
            request);  // ← Serializa el request a JSON para log
        ↑
     Usar @ para structured logging (JSON)

        // MEDIR TIEMPO DE EJECUCIÓN
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Ejecutar el siguiente behavior o handler
            var response = await next();

            stopwatch.Stop();

            // LOG DESPUÉS: Completado exitosamente
            _logger.LogInformation(
                "Completado {RequestName} en {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            // LOG ERROR: Falló con excepción
            _logger.LogError(ex,
                "Error ejecutando {RequestName} después de {ElapsedMilliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);

            throw;  // ← Re-lanzar para que llegue al controller
        }
    }
}
```

**Output en logs:**

```
2024-01-01 10:30:00 [INF] Iniciando CrearUserCommand con datos: {
    "NombreCompleto": "Juan Pérez",
    "Email": "juan@ejemplo.com",
    "Password": "******",  // ← Ocultar en producción
    "Rol": "Cliente"
}

2024-01-01 10:30:00 [INF] Completado CrearUserCommand en 234ms

// O si falla:
2024-01-01 10:30:00 [ERR] Error ejecutando CrearUserCommand después de 120ms
System.Exception: Email ya existe
```

---

#### 3. TransactionBehavior - Manejo de Transacciones

**Propósito:** Envolver Commands (escritura) en **transacciones de BD**.

```csharp
namespace DConceptos.Application.Common.Behaviors;

using DConceptos.Application.Common.Interfaces;
using MediatR;

/// <summary>
/// Behavior para manejar transacciones de base de datos.
/// Solo se aplica a Commands (no Queries).
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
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
        // FILTRO: Solo commands (IRequest<Result>), no queries
        if (IsQuery())
        {
            // Es query, no necesita transacción
            return await next();
        }

        // PASO 1: Iniciar transacción
        await using var transaction = await _context.BeginTransactionAsync(cancellationToken);
                     ↑
                await using asegura Dispose automático

        try
        {
            // PASO 2: Ejecutar handler
            var response = await next();

            // PASO 3: Commit si exitoso
            await transaction.CommitAsync(cancellationToken);
            ↑
         Guarda todos los cambios en la BD

            return response;
        }
        catch
        {
            // PASO 4: Rollback si falla
            await transaction.RollbackAsync(cancellationToken);
            ↑
         Deshace TODOS los cambios (nada se guarda)

            throw;  // ← Re-lanzar excepción
        }
    }

    private static bool IsQuery()
    {
        // Query típicamente tiene "Query" en el nombre
        return typeof(TRequest).Name.EndsWith("Query");
        ↑
     Convención: Commands = "XxxCommand", Queries = "XxxQuery"
    }
}
```

**¿Por qué es importante?**

```csharp
// ESCENARIO: Crear usuario Y enviar email de bienvenida

// ❌ SIN TransactionBehavior (peligroso)
public async Task<Result<Guid>> Handle(CrearUserCommand request, ...)
{
    // 1. Guardar usuario
    _context.Users.Add(user);
    await _context.SaveChangesAsync();  // ← Usuario guardado en BD

    // 2. Enviar email
    await _emailService.SendWelcomeEmail(user);  // ← Falla aquí!

    // PROBLEMA: Usuario YA está en BD pero email no se envió
    // Base de datos inconsistente
}

// ✅ CON TransactionBehavior (seguro)
public async Task<Result<Guid>> Handle(CrearUserCommand request, ...)
{
    // Behavior inició transacción antes de llegar aquí

    // 1. Guardar usuario
    _context.Users.Add(user);
    await _context.SaveChangesAsync();  // ← En transacción, no committed aún

    // 2. Enviar email
    await _emailService.SendWelcomeEmail(user);  // ← Falla aquí!

    // Behavior detecta excepción y hace ROLLBACK
    // Usuario NO se guarda, BD queda consistente
}
```

---

#### 4. CachingBehavior - Caché de Queries

**Propósito:** Cachear resultados de Queries para evitar consultas repetidas a BD.

```csharp
namespace DConceptos.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

/// <summary>
/// Behavior para cachear resultados de queries.
/// </summary>
public sealed class CachingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheableQuery  // ← Interfaz marker
{
    private readonly IDistributedCache _cache;

    public CachingBehavior(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // PASO 1: Generar cache key único
        var cacheKey = $"{typeof(TRequest).Name}:{GetRequestHash(request)}";
        ↑
     Ejemplo: "ObtenerUserPorIdQuery:abc123"

        // PASO 2: Intentar obtener del caché
        var cachedResponse = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (cachedResponse != null)
        {
            // CACHE HIT: Retornar desde caché (ultra rápido ~1ms)
            return JsonSerializer.Deserialize<TResponse>(cachedResponse)!;
        }

        // CACHE MISS: Ejecutar handler (lento ~50-200ms)
        var response = await next();

        // PASO 3: Guardar en caché
        var serialized = JsonSerializer.Serialize(response);

        await _cache.SetStringAsync(
            cacheKey,
            serialized,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                ↑
             Expira en 5 minutos
            },
            cancellationToken);

        return response;
    }

    private static string GetRequestHash(TRequest request)
    {
        // Generar hash único basado en los parámetros del request
        var json = JsonSerializer.Serialize(request);
        return Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(json)));
    }
}

// Interfaz marker para queries cacheables
public interface ICacheableQuery { }

// Uso:
public sealed record ObtenerUserPorIdQuery(Guid UserId)
    : IRequest<Result<UserDto>>, ICacheableQuery;
      ↑                          ↑
   Para MediatR          Indica que se puede cachear
```

---

#### Orden de Ejecución de Behaviors

El **orden importa** porque cada behavior envuelve al siguiente.

```csharp
// Registro en Program.cs (orden de registro = orden de ejecución)
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(LoggingBehavior<,>));  // 1️⃣ PRIMERO: Log inicio

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));  // 2️⃣ SEGUNDO: Validar

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(CachingBehavior<,>));  // 3️⃣ TERCERO: Caché

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(TransactionBehavior<,>));  // 4️⃣ CUARTO: Transacción

// Flujo:
// 1. LoggingBehavior (inicia log)
//    └─→ 2. ValidationBehavior (valida)
//        └─→ 3. CachingBehavior (busca en caché)
//            └─→ 4. TransactionBehavior (inicia transacción)
//                └─→ 5. HANDLER (tu código)
//                ▲─── 4. TransactionBehavior (commit/rollback)
//            ▲─── 3. CachingBehavior (guarda en caché)
//        ▲─── 2. ValidationBehavior (regresa resultado)
//    ▲─── 1. LoggingBehavior (log completado)
```

---

### 4. Mappings

#### MappingProfile

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Mappings/MappingProfile.cs`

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

        // Agregar otros mapeos según necesidad...
    }
}
```

---

## 🔧 INFRASTRUCTURE LAYER

> **¿Qué es Infrastructure Layer?**
>
> Es la capa que contiene las **implementaciones concretas** de las interfaces definidas en Application Layer. Aquí es donde configuramos:
>
> - **Entity Framework Core** (acceso a base de datos)
> - **Repositorios** (consultas SQL)
> - **Servicios externos** (email, SMS, APIs)
> - **Persistencia** (cómo guardar datos)
>
> **Regla de oro:** Infrastructure puede conocer Domain y Application, pero **Domain NUNCA debe depender de Infrastructure**. ni Aplication tampoco debe depender de Infrastructure

---

### 1. EF Core Configuration - Mapeo de Entidades a Tablas

#### ¿Qué es EF Core Configuration?

Entity Framework Core necesita saber **cómo convertir nuestras entidades de Domain en tablas de base de datos**.

**Problemas que resuelve:**

❌ **SIN Configuración (EF usa convenciones por defecto):**

```csharp
// User entity tiene Email (Value Object)
public Email Email { get; private set; }

// ❌ EF crea una tabla separada "Email" innecesariamente
// ❌ No valida longitudes de campos (riesgo de truncamiento)
// ❌ No crea índices (consultas lentas)
// ❌ Guarda DomainEvents en BD (no deberían persistirse)
```

✅ **CON Configuración (control total):**

```csharp
// ✅ Email se guarda como columna "Email" en tabla Users
// ✅ Longitudes máximas definidas (NombreCompleto: 200 chars)
// ✅ Índice único en Email (búsquedas rápidas + unicidad)
// ✅ DomainEvents ignorados (no se guardan en BD)
// ✅ Enum Rol se guarda como string (legible en BD)
```

---

#### UserConfiguration

**Propósito:** Define cómo Entity Framework Core debe mapear la entidad `User` a la tabla `Users` en la base de datos.

**¿Por qué es importante?**

1. **Control sobre la estructura de BD**: Nombres de tablas, columnas, tipos de datos
2. **Rendimiento**: Índices para búsquedas rápidas
3. **Integridad de datos**: Constraints (unique, required, maxlength)
4. **Value Objects**: Cómo persistir Email como columna en lugar de tabla separada
5. **Domain Events**: Excluir propiedades que NO deben guardarse

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Persistence/Configurations/UserConfiguration.cs`

```csharp
namespace DConceptos.Infrastructure.Persistence.Configurations;

using DConceptos.Domain.Entities;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Configuración de mapeo de Entity Framework Core para la entidad User.
/// Define cómo se persiste User en la base de datos.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // ════════════════════════════════════════════════════════════════
        // 1. CONFIGURACIÓN DE TABLA
        // ════════════════════════════════════════════════════════════════

        // Nombre de tabla en la BD: "Users"
        builder.ToTable("Users");

        // Primary Key: Columna "Id" (Guid)
        builder.HasKey(u => u.Id);

        // ════════════════════════════════════════════════════════════════
        // 2. PROPIEDADES SIMPLES
        // ════════════════════════════════════════════════════════════════

        // NombreCompleto: VARCHAR(200) NOT NULL
        // ¿Por qué 200? Nombres largos como "Juan Carlos De La Cruz Pérez"
        builder.Property(u => u.NombreCompleto)
            .HasMaxLength(200)
            .IsRequired();

        // PasswordHash: VARCHAR(500) NOT NULL
        // ¿Por qué 500? Hashes largos de bcrypt/PBKDF2 (≈300 chars)
        builder.Property(u => u.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        // Telefono: VARCHAR(20) NULL (opcional)
        // ¿Por qué 20? Formato internacional "+593 99 876 5432"
        builder.Property(u => u.Telefono)
            .HasMaxLength(20);

        // AvatarUrl: VARCHAR(500) NULL (opcional)
        // ¿Por qué 500? URLs de imágenes pueden ser largas
        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(500);

        // ════════════════════════════════════════════════════════════════
        // 3. ENUM COMO STRING
        // ════════════════════════════════════════════════════════════════

        // Rol: VARCHAR(50) NOT NULL
        // Se guarda como STRING en lugar de INT
        // ¿Por qué?
        // - ✅ Legible en BD: "SuperAdmin" en lugar de "1"
        // - ✅ Fácil de debuggear en consultas SQL
        // - ✅ No rompe si se reordenan los enum
        builder.Property(u => u.Rol)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        // Activo: BOOLEAN NOT NULL (boolean en PostgreSQL)
        builder.Property(u => u.Activo)
            .IsRequired();

        // ════════════════════════════════════════════════════════════════
        // 4. VALUE OBJECT - EMAIL (Owned Entity)
        // ════════════════════════════════════════════════════════════════

        // Email es un Value Object (clase Email con propiedad Value)
        // .OwnsOne() le dice a EF que NO cree una tabla separada
        // En su lugar, guarda Email.Value como columna "Email" en Users
        builder.OwnsOne(u => u.Email, emailBuilder =>
        {
            // Propiedad Value se mapea a columna "Email"
            // VARCHAR(255) NOT NULL
            emailBuilder.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(255)
                .IsRequired();

            // ════════════════════════════════════════════════════════════
            // ÍNDICE ÚNICO: Garantiza que no haya emails duplicados
            // ════════════════════════════════════════════════════════════
            // Ventajas:
            // 1. Constraint a nivel BD (incluso si una app externa inserta)
            // 2. Búsquedas ultra-rápidas: SELECT * WHERE Email = '...'
            // 3. Evita race conditions (2 usuarios registrándose simultáneamente)
            emailBuilder.HasIndex(e => e.Value)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");
        });

        // ════════════════════════════════════════════════════════════════
        // 5. CAMPOS DE AUDITORÍA (heredados de BaseEntity)
        // ════════════════════════════════════════════════════════════════

        // FechaCreacion: DATETIME2 NOT NULL
        // Se asigna automáticamente al crear la entidad
        builder.Property(u => u.FechaCreacion)
            .IsRequired();

        // CreadoPor: VARCHAR(100) NULL
        // Username o email del usuario que creó el registro
        builder.Property(u => u.CreadoPor)
            .HasMaxLength(100);

        // FechaModificacion: DATETIME2 NULL
        // Se actualiza automáticamente en cada SaveChanges()
        builder.Property(u => u.FechaModificacion);

        // ModificadoPor: VARCHAR(100) NULL
        // Username del último usuario que modificó el registro
        builder.Property(u => u.ModificadoPor)
            .HasMaxLength(100);

        // ════════════════════════════════════════════════════════════════
        // 6. IGNORAR PROPIEDADES QUE NO SE PERSISTEN
        // ════════════════════════════════════════════════════════════════

        // DomainEvents es una lista en memoria para el patrón Domain Events
        // NO debe guardarse en la base de datos
        // Se dispara en SaveChangesAsync() y luego se limpia
        builder.Ignore(u => u.DomainEvents);
    }
}
```

**📊 Resultado en PostgreSQL:**

```sql
CREATE TABLE "Users" (
    "Id" UUID PRIMARY KEY,
    "NombreCompleto" VARCHAR(200) NOT NULL,
    "Email" VARCHAR(255) NOT NULL,  -- ← Value Object mapeado como columna
    "PasswordHash" VARCHAR(500) NOT NULL,
    "Rol" VARCHAR(50) NOT NULL,     -- ← Enum guardado como string
    "Activo" BOOLEAN NOT NULL,
    "Telefono" VARCHAR(20) NULL,
    "AvatarUrl" VARCHAR(500) NULL,
    "CreatedAt" TIMESTAMP NOT NULL,
    "CreadoPor" VARCHAR(100) NULL,
    "UpdatedAt" TIMESTAMP NULL,
    "ModificadoPor" VARCHAR(100) NULL,

    -- Índice único para emails
    CONSTRAINT "IX_Users_Email" UNIQUE ("Email")
);

-- EF Core crea automáticamente este índice
CREATE UNIQUE INDEX "IX_Users_Email" ON "Users"("Email");
```

---

### 2. Repository Implementation - Acceso a Datos

#### ¿Qué es un Repository?

El **patrón Repository** es una **abstracción sobre el acceso a datos**.

**Flujo de dependencias:**

```
DOMAIN LAYER
   │
   │ Define: IUserRepository (interfaz)
   │ "Quiero buscar usuarios por email"
   │
   ▼
APPLICATION LAYER
   │
   │ Usa: IUserRepository en handlers
   │
   ▼
INFRASTRUCTURE LAYER
   │
   │ Implementa: UserRepository (clase concreta)
   │ "Aquí está el SQL para buscar por email"
```

**¿Por qué usar Repository en lugar de DbContext directo?**

| Aspecto                 | ❌ DbContext Directo                    | ✅ Repository Pattern                |
| ----------------------- | --------------------------------------- | ------------------------------------ |
| **Acoplamiento**        | Handler depende de EF Core              | Handler depende de abstracción       |
| **Testing**             | Difícil mockear DbContext               | Fácil mockear IUserRepository        |
| **Cambio de BD**        | Reescribir todos los handlers           | Solo cambiar implementación          |
| **Consultas complejas** | Código SQL mezclado con lógica          | Encapsulado en Repository            |
| **Queries específicas** | Handlers hacen `.Where()`, `.Include()` | Repository expone métodos semánticos |

**Ejemplo:**

```csharp
// ❌ Handler acoplado a EF Core
public class CreateUserCommandHandler
{
    private readonly DbContext _context; // ← EF Core directamente

    var user = await _context.Users
        .Include(u => u.Orders)           // ← Lógica de BD en handler
        .Where(u => u.Email == email)
        .FirstOrDefaultAsync();           // ← EF Core específico
}

// ✅ Handler usa abstracción
public class CreateUserCommandHandler
{
    private readonly IUserRepository _repository; // ← Interfaz

    var user = await _repository.ObtenerPorEmailAsync(email); // ← Semántico
}
```

---

#### UserRepository

**Propósito:** Implementa la interfaz `IUserRepository` (definida en Domain) usando Entity Framework Core.

**Responsabilidades:**

1. **Consultas complejas**: Buscar usuarios por diferentes criterios
2. **Encapsular EF Core**: Los handlers NO conocen `.Where()`, `.Include()`, etc.
3. **Operaciones CRUD**: Agregar, actualizar, eliminar usuarios
4. **Queries optimizadas**: `.AsNoTracking()`, proyecciones, índices

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Repositories/UserRepository.cs`

```csharp
namespace DConceptos.Infrastructure.Repositories;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Entities;
using DConceptos.Domain.Enums;
using DConceptos.Domain.Repositories;
using DConceptos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Implementación del repositorio de usuarios usando Entity Framework Core.
/// Encapsula toda la lógica de acceso a datos para la entidad User.
/// </summary>
/// <remarks>
/// ¿Por qué esta clase está en Infrastructure?
///
/// - Domain: Define QUÉ operaciones necesita (IUserRepository)
/// - Infrastructure: Define CÓMO se implementan (SQL, EF Core)
///
/// Ventajas:
/// - Application Layer NO conoce EF Core
/// - Fácil cambiar a Dapper, MongoDB, etc.
/// - Queries complejas encapsuladas
/// </remarks>
public class UserRepository : IUserRepository
{
    private readonly IApplicationDbContext _context;

    public UserRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    // ════════════════════════════════════════════════════════════════
    // CONSULTAS (Queries)
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// Busca un usuario por su ID.</summary>
    /// <remarks>
    /// SQL Generado:
    /// SELECT * FROM Users WHERE Id = @id
    ///
    /// Usa el índice de Primary Key (ultra-rápido)
    /// </remarks>
    public async Task<User?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <summary>
    /// Busca un usuario por su email.
    /// </summary>
    /// <remarks>
    /// SQL Generado:
    /// SELECT * FROM Users WHERE Email = @emailValue
    ///
    /// Usa el índice IX_Users_Email (rápido)
    /// Recuerda: Email es un Value Object, accedemos a .Value
    /// </remarks>
    public async Task<User?> ObtenerPorEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == email.Value, cancellationToken);
    }

    /// <summary>
    /// Verifica si un email ya existe en la base de datos.
    /// </summary>
    /// <remarks>
    /// SQL Generado:
    /// SELECT CASE WHEN EXISTS(
    ///     SELECT 1 FROM Users WHERE Email = @emailValue
    /// ) THEN 1 ELSE 0 END
    ///
    /// ¿Por qué .AnyAsync() en lugar de .FirstOrDefaultAsync()?
    /// - Más rápido: Solo necesita encontrar 1 registro, no devolverlo completo
    /// - Menos memoria: No carga la entidad User completa
    /// - Más claro: Retorna bool directamente
    /// </remarks>
    public async Task<bool> ExisteEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(u => u.Email.Value == email.Value, cancellationToken);
    }

    /// <summary>
    /// Obtiene todos los profesionales técnicos activos.
    /// </summary>
    /// <remarks>
    /// SQL Generado:
    /// SELECT * FROM Users
    /// WHERE Rol = 'ProfesionalTecnico' AND Activo = 1
    ///
    /// Caso de uso:
    /// - Asignar un profesional a una nueva solicitud
    /// - Mostrar dropdown de profesionales disponibles
    /// </remarks>
    public async Task<List<User>> ObtenerProfesionalesDisponiblesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => u.Rol == RolUser.ProfesionalTecnico && u.Activo)
            .ToListAsync(cancellationToken);
    }

    // ════════════════════════════════════════════════════════════════
    // COMANDOS (Commands) - Operaciones de Escritura
    // ════════════════════════════════════════════════════════════════

    // ⚠️ IMPORTANTE: Estas operaciones NO guardan en BD inmediatamente
    // Solo agregan/marcan entidades en el ChangeTracker de EF Core
    // El guardado real ocurre cuando se llama _context.SaveChangesAsync()

    /// <summary>
    /// Agrega un nuevo usuario al ChangeTracker.
    /// </summary>
    /// <remarks>
    /// ⚠️ NO guarda en BD hasta llamar SaveChangesAsync()
    ///
    /// Ventaja del patrón Unit of Work:
    /// - Puedes agregar múltiples usuarios en una sola transacción
    /// - Si falla SaveChangesAsync(), NADA se guarda (atomicidad)
    /// </remarks>
    public void Agregar(User usuario)
    {
        _context.Users.Add(usuario);
    }

    /// <summary>
    /// Marca un usuario como modificado.
    /// </summary>
    /// <remarks>
    /// ⚠️ NO actualiza en BD hasta llamar SaveChangesAsync()
    ///
    /// EF Core detecta automáticamente qué propiedades cambiaron
    /// y genera UPDATE solo con esas columnas
    ///
    /// Ejemplo:
    /// usuario.ActualizarTelefono("0998765432");
    /// _repository.Actualizar(usuario);
    /// await _context.SaveChangesAsync(); // ← Aquí se ejecuta UPDATE
    /// </remarks>
    public void Actualizar(User usuario)
    {
        _context.Users.Update(usuario);
    }

    /// <summary>
    /// Marca un usuario para eliminación (soft delete recomendado).
    /// </summary>
    /// <remarks>
    /// ⚠️ RECOMENDACIÓN: Usar "Soft Delete" en lugar de eliminar físicamente
    ///
    /// En lugar de:
    /// _repository.Eliminar(usuario); // ← DELETE FROM Users
    ///
    /// Usar:
    /// usuario.Desactivar(); // ← UPDATE Users SET Activo = 0
    ///
    /// Ventajas Soft Delete:
    /// - ✅ Auditoría: Sabes quién fue eliminado y cuándo
    /// - ✅ Recuperación: Puedes reactivar usuarios
    /// - ✅ Integridad referencial: No rompe relaciones (Solicitudes, Proyectos)
    /// - ✅ Histórico: Reportes incluyen usuarios históricos
    /// </remarks>
    public void Eliminar(User usuario)
    {
        _context.Users.Remove(usuario);
    }
}
```

**📖 Ejemplo de Uso en Handler:**

```csharp
public class CreateUserCommandHandler
{
    private readonly IUserRepository _repository;
    private readonly IApplicationDbContext _context;

    public async Task<Result<Guid>> Handle(CreateUserCommand request, ...)
    {
        // 1. Verificar email único usando Repository
        var emailExists = await _repository.ExisteEmailAsync(email);
        if (emailExists) return Result<Guid>.Failure(...);

        // 2. Crear usuario
        var user = User.Create(...);

        // 3. Agregar a ChangeTracker (NO guarda aún)
        _repository.Agregar(user);

        // 4. AQUÍ es donde realmente se guarda en BD
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(user.Id);
    }
}
```

---

### 3. Password Service - Arquitectura Correcta

> ⚠️ **IMPORTANTE - CLEAN ARCHITECTURE**: Application Layer NO debe depender directamente de librerías de Infrastructure como `IPasswordHasher<User>` de Identity. En su lugar, Application define **SU PROPIA interfaz** (`IPasswordService`) y Infrastructure la implementa.

---

#### 🏗️ Problema Arquitectónico

**❌ INCORRECTO (Violación de Clean Architecture):**

```csharp
// Application Layer depende de Microsoft.AspNetCore.Identity
using Microsoft.AspNetCore.Identity;

public class CreateUserCommandHandler
{
    private readonly IPasswordHasher<User> _passwordHasher; // ← De Identity (Infrastructure)

    // ❌ Application está ACOPLADO a una librería de Infrastructure
}
```

**¿Por qué está mal?**

- ❌ Application depende directamente de `Microsoft.AspNetCore.Identity`
- ❌ Viola la regla de dependencias de Clean Architecture
- ❌ Difícil de cambiar a otro algoritmo (BCrypt, Argon2)
- ❌ Difícil de testear (mockear Identity)

---

**✅ CORRECTO (Inversión de Dependencias):**

```csharp
// Application Layer define SU PROPIA interfaz
using DConceptos_APK.Application.Common.Interfaces;

public class CreateUserCommandHandler
{
    private readonly IPasswordService _passwordService; // ← Definido en Application

    // ✅ Application independiente de Infrastructure
}
```

---

#### 📋 Flujo de Dependencias Correcto

```
┌─────────────────────────────────────────────┐
│ APPLICATION LAYER                           │
│ ✅ Define: IPasswordService (interfaz)      │
│ ✅ Usa: IPasswordService en handlers        │
│ ✅ NO conoce Identity ni ninguna librería   │
└──────────────────┬──────────────────────────┘
                   │ Application define QUÉ necesita
                   │ Infrastructure implementa CÓMO lo hace
                   ▼
┌─────────────────────────────────────────────┐
│ INFRASTRUCTURE LAYER                        │
│ ✅ Implementa: PasswordService              │
│ ✅ Usa internamente: IPasswordHasher<User>  │
│ ✅ Puede cambiar a BCrypt, Argon2, etc.     │
│    sin afectar Application                  │
└─────────────────────────────────────────────┘
```

**Ventajas:**

- ✅ Application independiente de librerías externas
- ✅ Fácil de testear (mockear IPasswordService)
- ✅ Flexibilidad para cambiar implementación
- ✅ Respeta Clean Architecture
- ✅ Single Responsibility Principle

---

#### PASO 1: Definir Interfaz en Application Layer

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/IPasswordService.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio para operaciones de contraseñas.
/// Abstracción definida en Application, implementada en Infrastructure.
/// </summary>
/// <remarks>
/// ¿Por qué esta interfaz está en Application?
///
/// - Clean Architecture: Application NO debe depender de librerías de Infrastructure
/// - Inversión de Dependencias: Application define lo que necesita
/// - Flexibilidad: Cambiar de PBKDF2 a BCrypt, Argon2 sin tocar Application
/// - Testabilidad: Fácil de mockear en tests unitarios
/// - Sin acoplamiento a User: La interfaz no depende de ninguna entidad de Domain
/// </remarks>
public interface IPasswordService
{
    /// <summary>
    /// Hashea una contraseña de forma segura.
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <returns>Hash de la contraseña (incluye salt embebido)</returns>
    string HashPassword(string password);

    /// <summary>
    /// Verifica si una contraseña coincide con el hash almacenado.
    /// </summary>
    /// <param name="hashedPassword">Hash almacenado en la base de datos</param>
    /// <param name="providedPassword">Contraseña proporcionada por el usuario</param>
    /// <returns>True si la contraseña es correcta, False en caso contrario</returns>
    bool VerifyPassword(string hashedPassword, string providedPassword);
}
```

---

#### PASO 2: Implementar en Infrastructure Layer

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Services/PasswordService.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Implementación del servicio de contraseñas usando ASP.NET Core Identity (IPasswordHasher).
/// </summary>
/// <remarks>
/// ¿Por qué pasamos null! al IPasswordHasher?
///
/// ASP.NET Core Identity define IPasswordHasher&lt;TUser&gt; con un parámetro TUser,
/// pero la implementación por defecto (PasswordHasher&lt;TUser&gt;) NUNCA usa ese
/// objeto para calcular el hash — solo existe por coherencia en la API de Identity.
/// Al pasar null! estamos siendo completamente correctos en la práctica:
///   - El hash resultante es idéntico al que generaría Identity con un User real.
///   - No hay NullReferenceException porque el código interno no lo accede.
///   - La interfaz IPasswordService se mantiene sin acoplamiento a User.
///
/// Algoritmo interno de Identity: PBKDF2 con HMAC-SHA256, 100.000 iteraciones,
/// 128-bit salt aleatorio, 256-bit subkey. Es seguro para producción.
/// </remarks>
public class PasswordService : IPasswordService
{
    private readonly IPasswordHasher<User> _passwordHasher;

    public PasswordService(IPasswordHasher<User> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    /// <summary>
    /// Hashea la contraseña usando Identity.
    /// Pasamos null! porque PasswordHasher&lt;TUser&gt; no usa el objeto User internamente.
    /// </summary>
    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(null!, password);
    }

    /// <summary>
    /// Verifica la contraseña usando Identity.
    /// Pasamos null! por la misma razón que en HashPassword.
    /// </summary>
    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            null!,
            hashedPassword,
            providedPassword);

        // PasswordVerificationResult.SuccessRehashNeeded significa que la contraseña
        // es correcta pero el hash usa parámetros antiguos y debería rehacerse.
        // Lo tratamos como éxito para no bloquear el login del usuario.
        return result == PasswordVerificationResult.Success
            || result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}
```

---

#### PASO 3: Registrar en Infrastructure DI

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/DependencyInjection.cs`

```csharp
namespace DConceptos_APK.Infrastructure;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Configuración de Dependency Injection para Infrastructure Layer.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // IPasswordHasher<User> es INTERNO de Infrastructure.
        // Solo PasswordService lo conoce; Application nunca lo ve.
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        // IPasswordService es la INTERFAZ de Application.
        // Los handlers inyectan esta interfaz, no IPasswordHasher.
        services.AddScoped<IPasswordService, PasswordService>();

        // ... otros servicios de Infrastructure ...

        return services;
    }
}
```

**Paquete NuGet requerido:**

```xml
<!-- En src/DConceptos_APK.Infrastructure/DConceptos_APK.Infrastructure.csproj -->
<PackageReference Include="Microsoft.AspNetCore.Identity.Core" Version="9.0.1" />
```

---

#### PASO 4: Usar en Application Layer (Handlers)

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/CreateUser/CreateUserCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.CreateUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handler para crear un nuevo usuario en el sistema.
/// </summary>
public sealed class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService; // ✅ Interfaz de Application

    public CreateUserCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService) // ✅ Inyección correcta
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<Result<Guid>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Crear Email value object
            var email = Email.Create(request.Email);

            // 2. Verificar que el email no exista
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.Value == email.Value, cancellationToken);

            if (emailExists)
                return Result<Guid>.Failure(
                    Error.Validation("USER_EMAIL_DUPLICATE",
                        "Ya existe un usuario con este email"));

            // 3. Crear usuario (sin password aún)
            var user = User.Create(
                request.CompleteName,
                email,
                request.Rol,
                request.Telefono);

            // 4. ✅ Hashear contraseña usando IPasswordService
            var hashedPassword = _passwordService.HashPassword(user, request.Password);
            user.SetPasswordHash(hashedPassword);

            // 5. Guardar en base de datos
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // 6. Domain events se publican automáticamente

            return Result<Guid>.Success(user.Id);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

#### 📖 Ejemplo: Login con IPasswordService

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/Login/LoginCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.Login;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService; // ✅ Usa IPasswordService
    private readonly IJwtTokenGenerator _jwtGenerator;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService,
        IJwtTokenGenerator jwtGenerator)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<Result<LoginResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Email value object
        var email = Email.Create(request.Email);

        // 2. Buscar usuario por email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == email.Value, cancellationToken);

        if (user == null)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized("LOGIN_FAILED",
                    "Email o contraseña incorrectos"));

        // 3. ✅ Verificar contraseña usando IPasswordService (sin pasar User)
        var isPasswordValid = _passwordService.VerifyPassword(
            user.PasswordHash,
            request.Password);

        if (!isPasswordValid)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized("LOGIN_FAILED",
                    "Email o contraseña incorrectos"));

        // 4. Verificar que el usuario esté activo
        if (!user.Activo)
            return Result<LoginResponse>.Failure(
                Error.Forbidden("USER_INACTIVE",
                    "El usuario está desactivado"));

        // 5. Generar JWT token
        var token = _jwtGenerator.GenerateToken(user);

        // 6. Registrar último acceso
        user.RegistrarUltimoAcceso();
        await _context.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(
            new LoginResponse(token, user.Id, user.Rol));
    }
}
```

---

#### 📊 Comparación: Antes vs Después

| Aspecto                 | ❌ ANTES (Incorrecto)           | ✅ DESPUÉS (Correcto)             |
| ----------------------- | ------------------------------- | --------------------------------- |
| **Interfaz usada**      | `IPasswordHasher<User>`         | `IPasswordService`                |
| **Dónde está definida** | `Microsoft.AspNetCore.Identity` | `Application.Common.Interfaces`   |
| **Acoplamiento**        | Application → Identity          | Application → SU interfaz         |
| **Flexibilidad**        | Difícil cambiar algoritmo       | Fácil cambiar implementación      |
| **Testing**             | Difícil mockear Identity        | Fácil mockear IPasswordService    |
| **Clean Architecture**  | ❌ Violado                      | ✅ Respetado                      |
| **Responsabilidad**     | Application conoce detalles     | Infrastructure encapsula detalles |

---

#### � Nota sobre implementaciones alternativas

> La implementación principal `PasswordService` ya usa PBKDF2 sin Identity. No se necesita una clase alternativa separada. Si en el futuro necesitas cambiar a Argon2 u otro algoritmo, solo reemplazas el cuerpo de `PasswordService` — la interfaz y todos los handlers quedan sin cambios.

---

### 4. DbContext - Punto de Entrada a la Base de Datos

#### ¿Qué es ApplicationDbContext?

El **DbContext** es el **corazón de Entity Framework Core**. Es la clase que:

1. **Representa una sesión con la base de datos**
2. **Expone DbSets** (colecciones de entidades)
3. **Gestiona el ChangeTracker** (detecta cambios en entidades)
4. **Ejecuta migraciones** (crea/actualiza tablas)
5. **Aplica configuraciones** (UserConfiguration, etc.)

**Implementa la interfaz `IApplicationDbContext`** definida en Application Layer.

**Flujo de dependencias:**

```
APPLICATION LAYER
   │
   │ Define: IApplicationDbContext (interfaz)
   │ "Necesito acceder a Users y guardar cambios"
   │
   ▼
INFRASTRUCTURE LAYER
   │
   │ Implementa: ApplicationDbContext (clase concreta con EF Core)
   │ "Aquí está PostgreSQL con Entity Framework"
```

**¿Por qué IApplicationDbContext y no DbContext directo?**

| Aspecto          | ❌ DbContext Directo           | ✅ IApplicationDbContext         |
| ---------------- | ------------------------------ | -------------------------------- |
| **Acoplamiento** | Application → EF Core          | Application → Abstracción        |
| **Testing**      | Necesitas BD real o InMemory   | Mockeas la interfaz fácilmente   |
| **Flexibilidad** | Atado a EF Core                | Puedes cambiar a Dapper, ADO.NET |
| **Claridad**     | Exposición de métodos internos | Solo expone lo necesario         |

---

#### ApplicationDbContext

**Propósito:** Representa la sesión de base de datos y expone las entidades como DbSets.

**Responsabilidades:**

1. **Exponer DbSets**: `DbSet<User>`, `DbSet<Solicitud>`, etc.
2. **Aplicar configuraciones**: Cargar UserConfiguration, etc.
3. **SaveChangesAsync()**: Guardar cambios en BD
4. **Publicar Domain Events**: Antes de guardar, disparar eventos
5. **Auditoría automática**: Rellenar FechaCreacion, ModificadoPor, etc.

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Persistence/ApplicationDbContext.cs`

```csharp
namespace DConceptos.Infrastructure.Persistence;

using DConceptos.Application.Common.Interfaces;
using DConceptos.Domain.Entities;
using DConceptos.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Contexto principal de Entity Framework Core.
/// Representa una sesión con la base de datos.
/// </summary>
/// <remarks>
/// Responsabilidades:
/// 1. Exponer DbSets (Users, Solicitudes, Proyectos...)
/// 2. Aplicar configuraciones de mapeo (UserConfiguration)
/// 3. Publicar Domain Events en SaveChangesAsync()
/// 4. Auditoría automática (FechaCreacion, ModificadoPor)
/// 5. Gestionar transacciones (BeginTransaction, Commit, Rollback)
/// </remarks>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    // ════════════════════════════════════════════════════════════════
    // DBSETS - Colecciones de Entidades
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// DbSet de usuarios.
    /// Equivalente a: SELECT * FROM Users
    /// </summary>
    /// <remarks>
    /// Set<User>() es más moderno que DbSet<User>
    /// Permite null-safety en C# 11+
    /// </remarks>
    public DbSet<User> Users => Set<User>();

    // Aquí se agregarán más DbSets:
    // public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    // public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    // public DbSet<Factura> Facturas => Set<Factura>();

    // ════════════════════════════════════════════════════════════════
    // CONSTRUCTOR
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// Constructor que recibe opciones de configuración.
    /// </summary>
    /// <remarks>
    /// DbContextOptions incluye:
    /// - Connection string
    /// - Provider (PostgreSQL, SQL Server, SQLite...)
    /// - Migraciones
    /// - Logging
    ///
    /// Se configura en Program.cs:
    /// builder.Services.AddDbContext<ApplicationDbContext>(options =>
    ///     options.UseNpgsql(connectionString));
    /// </remarks>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ════════════════════════════════════════════════════════════════
    // CONFIGURACIÓN DEL MODELO (OnModelCreating)
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// Configura el modelo de base de datos.
    /// Se ejecuta una vez al inicializar el contexto.
    /// </summary>
    /// <remarks>
    /// ApplyConfigurationsFromAssembly escanea todo el assembly y aplica
    /// automáticamente TODAS las clases que implementen IEntityTypeConfiguration&lt;T&gt;.
    ///
    /// Ventaja: cuando agregues nuevas entidades (Solicitud, Proyecto, Factura...)
    /// y sus Configuration, se aplicarán solas sin tocar este método.
    /// </remarks>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Una sola línea aplica UserConfiguration, SolicitudConfiguration,
        // ProyectoConfiguration y todas las que agregues en el futuro.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    // ════════════════════════════════════════════════════════════════
    // SAVE CHANGES - Guardar Cambios en BD
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// Guarda todos los cambios en la base de datos.
    /// </summary>
    /// <remarks>
    /// IMPORTANTE: Aquí se pueden implementar funcionalidades adicionales:
    ///
    /// 1. PUBLICAR DOMAIN EVENTS:
    ///    - Antes de guardar, recorrer entidades con eventos pendientes
    ///    - Publicarlos usando MediatR
    ///    - Limpiar la lista de eventos
    ///
    /// 2. AUDITORÍA AUTOMÁTICA:
    ///    - Detectar entidades agregadas → Rellenar FechaCreacion, CreadoPor
    ///    - Detectar entidades modificadas → Rellenar FechaModificacion, ModificadoPor
    ///
    /// 3. SOFT DELETE:
    ///    - Interceptar .Remove() → Cambiar a UPDATE SET Activo = 0
    ///
    /// 4. VALIDACIONES FINALES:
    ///    - Verificar que no haya datos inconsistentes antes de guardar
    ///
    /// Ejemplo de implementación completa:
    ///
    /// public override async Task<int> SaveChangesAsync(...)
    /// {
    ///     // 1. Auditoría automática
    ///     foreach (var entry in ChangeTracker.Entries<BaseEntity>())
    ///     {
    ///         if (entry.State == EntityState.Added)
    ///         {
    ///             entry.Entity.FechaCreacion = DateTime.UtcNow;
    ///             entry.Entity.CreadoPor = _currentUserService.UserId;
    ///         }
    ///         if (entry.State == EntityState.Modified)
    ///         {
    ///             entry.Entity.FechaModificacion = DateTime.UtcNow;
    ///             entry.Entity.ModificadoPor = _currentUserService.UserId;
    ///         }
    ///     }
    ///
    ///     // 2. Publicar Domain Events
    ///     var domainEvents = ChangeTracker.Entries<AggregateRoot>()
    ///         .SelectMany(e => e.Entity.DomainEvents)
    ///         .ToList();
    ///
    ///     foreach (var domainEvent in domainEvents)
    ///         await _mediator.Publish(domainEvent);
    ///
    ///     // 3. Limpiar eventos
    ///     ChangeTracker.Entries<AggregateRoot>()
    ///         .ToList()
    ///         .ForEach(e => e.Entity.ClearDomainEvents());
    ///
    ///     // 4. Guardar en BD
    ///     return await base.SaveChangesAsync(cancellationToken);
    /// }
    /// </remarks>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar publicación de Domain Events
        // TODO: Implementar auditoría automática
        // TODO: Implementar soft delete

        return await base.SaveChangesAsync(cancellationToken);
    }

       public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Database.BeginTransactionAsync(cancellationToken);
    }
}
```

**📋 Registro en Dependency Injection:**

**Ubicación:** `src/DConceptos_APK.Infrastructure/DependencyInjection.cs`

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ════════════════════════════════════════════════════════════════
        // CONFIGURAR ENTITY FRAMEWORK CORE
        // ════════════════════════════════════════════════════════════════

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    // Habilitar retry automático en caso de fallas transitorias
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);

                    // Timeout de comandos (segundos)
                    npgsqlOptions.CommandTimeout(30);

                    // Especificar assembly de migraciones
                    npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                })
        );

        // Registrar IApplicationDbContext (interfaz de Application)
        // Handlers inyectan IApplicationDbContext, no ApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }
}
```

**📊 Connection String en appsettings.json:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=DConceptosDB;Username=postgres;Password=tu_password"
  }
}
```

**Paquete NuGet requerido:**

```xml
<!-- En src/DConceptos_APK.Infrastructure/DConceptos_APK.Infrastructure.csproj -->
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="9.0.1" />
```

---

## 🌐 PRESENTATION LAYER

### 1. Controllers

#### UsersController

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Controllers/UsersController.cs`

```csharp
namespace DConceptos.WebApi.Controllers;

using DConceptos.Application.Features.Users.Commands.CrearUser;
using DConceptos.Application.Features.Users.Queries.ObtenerUserPorId;
using DConceptos.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Crear un nuevo usuario
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    [SwaggerOperation(Summary = "Crear usuario", Description = "Crea un nuevo usuario (solo administradores)")]
    [SwaggerResponse(200, "User creado exitosamente")]
    [SwaggerResponse(400, "Datos inválidos")]
    [SwaggerResponse(403, "Sin permisos")]
    public async Task<IActionResult> CrearUser([FromBody] CrearUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error.Message });

        return CreatedAtAction(
            nameof(ObtenerUser),
            new { id = result.Value },
            new { id = result.Value });
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Obtener usuario", Description = "Obtiene un usuario por su ID")]
    [SwaggerResponse(200, "User encontrado")]
    [SwaggerResponse(404, "User no encontrado")]
    public async Task<IActionResult> ObtenerUser(Guid id)
    {
        var query = new ObtenerUserPorIdQuery(id);
        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return NotFound(new { error = result.Error.Message });

        return Ok(result.Value);
    }
}
```

#### AuthController

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Controllers/AuthController.cs`

```csharp
namespace DConceptos.WebApi.Controllers;

using DConceptos.Application.Features.Users.Commands.CrearUser;
using DConceptos.Application.Features.Users.Queries.ObtenerUserPorId;
using DConceptos.WebApi.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public AuthController(IMediator mediator, IJwtTokenGenerator tokenGenerator)
    {
        _mediator = mediator;
        _tokenGenerator = tokenGenerator;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    [HttpPost("register")]
    [SwaggerOperation(Summary = "Registrar nuevo usuario")]
    [SwaggerResponse(200, "User registrado exitosamente")]
    [SwaggerResponse(400, "Datos inválidos")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new CrearUserCommand(
            request.NombreCompleto,
            request.Email,
            request.Password,
            request.Rol,
            request.Telefono
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error.Message });

        // Obtener el usuario creado para generar el token
        var usuarioResult = await _mediator.Send(new ObtenerUserPorIdQuery(result.Value));

        if (usuarioResult.IsFailure)
            return BadRequest(new { error = "Error obteniendo usuario" });

        // Generar JWT token para auto-login
        var token = _tokenGenerator.GenerarToken(usuarioResult.Value);

        return Ok(new
        {
            message = "Usuario registrado exitosamente",
            usuarioId = result.Value,
            token = token,
            rol = usuarioResult.Value.Rol
        });
    }
}

public record RegisterRequest(
    string NombreCompleto,
    string Email,
    string Password,
    DConceptos.Domain.Enums.RolUser Rol,
    string? Telefono = null
);
```

---

### 2. JWT Authentication

> **⚠️ ARQUITECTURA CORRECTA - Clean Architecture**
>
> **JWT Token Generation pertenece a INFRASTRUCTURE LAYER**, NO a WebApi.
>
> **Razón:** La generación de tokens JWT es lógica de infraestructura independiente de HTTP:
>
> - NO depende de HttpContext, Request, Response
> - Puede usarse en aplicaciones de consola, workers, SignalR
> - Es un servicio técnico de infraestructura, no específico de API
>
> **Ubicación correcta:**
>
> - Interface: `Application/Common/Interfaces/IJwtTokenGenerator.cs`
> - Implementación: `Infrastructure/Services/JwtTokenGenerator.cs`
> - Registro DI: `Infrastructure/DependencyInjection.cs`

#### IJwtTokenGenerator Interface

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/IJwtTokenGenerator.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

using DConceptos_APK.Domain.Entities;

/// <summary>
/// Servicio para generar tokens JWT.
/// Definido en Application, implementado en Infrastructure.
/// </summary>
/// <remarks>
/// ¿Por qué esta interfaz está en Application?
///
/// - Clean Architecture: Application define QUÉ necesita (contrato)
/// - Infrastructure implementa CÓMO lo hace (detalles técnicos)
/// - Desacoplamiento: Cambiar de JWT a OAuth no afecta Application
/// - Testabilidad: Fácil de mockear en tests unitarios
/// </remarks>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Genera un token JWT para el usuario especificado.
    /// </summary>
    /// <param name="usuario">Usuario para el cual generar el token</param>
    /// <returns>Token JWT como string</returns>
    string GenerateToken(User usuario);
}
```

#### JwtTokenGenerator Implementation

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Services/JwtTokenGenerator.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

/// <summary>
/// Implementación del generador de tokens JWT usando System.IdentityModel.Tokens.Jwt.
/// </summary>
/// <remarks>
/// ¿Por qué esta clase está en Infrastructure?
///
/// - NO depende de HttpContext (puede usarse fuera de HTTP)
/// - Lógica técnica de generación de tokens (algoritmos criptográficos)
/// - Puede usarse en consola, workers, SignalR, gRPC
/// - Infrastructure maneja detalles técnicos de seguridad
///
/// Algoritmo: HMAC-SHA256 con clave simétrica
/// Expira: Configurable vía appsettings (default: 12 horas)
/// Claims incluidos: UserId, Email, Role, Name
/// </remarks>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User usuario)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");

        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey is not configured.");

        var issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException("JwtSettings:Issuer is not configured.");

        var audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException("JwtSettings:Audience is not configured.");

        var expirationHours = int.TryParse(jwtSettings["ExpirationHours"], out var hours)
            ? hours
            : 12;

        // Crear claims del usuario
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email.Value),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Email.Value),
            new Claim("userId", usuario.Id.ToString()),
            new Claim("activo", usuario.Activo.ToString())
        };

        // Crear clave de firma
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Crear token
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expirationHours),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

#### Registro en Infrastructure DI

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/DependencyInjection.cs`

```csharp
// Registrar JWT Token Generator
services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
```

**Paquetes NuGet requeridos en Infrastructure:**

```xml
<!-- JWT Token Generation -->
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.3.1" />
<PackageReference Include="Microsoft.IdentityModel.Tokens" Version="7.3.1" />
```

---

### 3. Authorization

#### Program.cs Configuration

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Program.cs`

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("Secret key not configured");

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireSuperAdminRole", policy =>
        policy.RequireRole("SuperAdmin"));

    options.AddPolicy("RequireAdministradorRole", policy =>
        policy.RequireRole("SuperAdmin", "Administrador"));

    options.AddPolicy("RequireProfesionalRole", policy =>
        policy.RequireRole("SuperAdmin", "Administrador", "ProfesionalTecnico"));

    options.AddPolicy("RequireClientRole", policy =>
        policy.RequireRole("Cliente"));
});

var app = builder.Build();

// Middleware
app.UseAuthentication();
app.UseAuthorization();

app.Run();
```

#### appsettings.json

✅ **CONFIGURACIÓN PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/appsettings.json`

```json
{
  "JwtSettings": {
    "SecretKey": "TuClaveSecretaSuperSeguraDeAlMenos32Caracteres",
    "Issuer": "DConceptosAPI",
    "Audience": "DConceptosClients"
  }
}
```

---

## 🔄 FLUJO COMPLETO DE CASOS DE USO

📘 **FLUJOS EXPLICATIVOS (No implementar - son diagramas de flujo)**

### Caso de Uso 1: Crear User

#### Flujo Completo

```
1. Cliente hace POST a /api/usuarios
   └─→ Body: { "nombreCompleto": "Juan Pérez", "email": "juan@gmail.com", ... }

2. UsersController recibe la petición
   └─→ await _mediator.Send(CrearUserCommand)

3. MediatR enruta al CrearUserCommandHandler

4. ValidationBehavior valida el command (FluentValidation)
   └─→ Valida formato email, longitud nombre, etc.

5. Handler ejecuta la lógica:
   a. Crea Email Value Object
      └─→ Email.Create() valida formato
   b. Verifica email único en BD
      └─→ _context.Users.AnyAsync()
   c. Crea User entity
      └─→ User.Crear() valida reglas de negocio
   d. Hashea contraseña
      └─→ _passwordHasher.HashPassword()
   e. Actualiza propiedades opcionales
      └─→ usuario.ActualizarTelefono()
   f. Guarda en BD
      └─→ _context.SaveChangesAsync()
   g. Domain Events se publican automáticamente
      └─→ UserRegistradoEvent

6. Handler retorna Result<Guid>
   └─→ Success con ID del usuario o Failure con error

7. Controller procesa resultado
   └─→ 201 Created con ID o 400 BadRequest con error

8. Consumers reaccionan a UserRegistradoEvent
   └─→ Enviar email de bienvenida
   └─→ Registrar en logs
   └─→ Actualizar estadísticas
```

#### Código Ejemplo Completo

📘 **EJEMPLO DE USO COMPLETO (No implementar exactamente así)**

```csharp
// 1. REQUEST - Cliente hace POST
POST /api/usuarios
Content-Type: application/json
{
  "nombreCompleto": "Juan Pérez",
  "email": "juan.perez@gmail.com",
  "password": "Password123!",
  "rol": "Cliente",
  "telefono": "0998765432"
}

// 2. CONTROLLER - Recibe y envía a MediatR
[HttpPost]
public async Task<IActionResult> CrearUser([FromBody] CrearUserCommand command)
{
    var result = await _mediator.Send(command);

    if (result.IsFailure)
        return BadRequest(new { error = result.Error.Message });

    return CreatedAtAction(nameof(ObtenerUser),
        new { id = result.Value },
        new { id = result.Value });
}

// 3. HANDLER - Procesa el command
public async Task<Result<Guid>> Handle(
    CrearUserCommand request,
    CancellationToken cancellationToken)
{
    try
    {
        // a. Crear Email Value Object
        var email = Email.Create(request.Email); // Lanza InvalidValueException si inválido

        // b. Verificar email único
        var emailExiste = await _context.Users
            .AnyAsync(u => u.Email.Value == email.Value, cancellationToken);

        if (emailExiste)
            return Result<Guid>.Failure(Error.Conflict(
                "USUARIO_EMAIL_DUPLICADO",
                "Ya existe un usuario con este email"));

        // c. Crear User
        var usuario = User.Crear(
            nombreCompleto: request.NombreCompleto,
            email: email,
            passwordHash: string.Empty,
            rol: request.Rol); // Lanza excepciones si inválido

        // d. Hashear contraseña
        var passwordHash = _passwordHasher.HashPassword(usuario, request.Password);
        usuario.ActualizarPassword(passwordHash);

        // e. Actualizar teléfono
        if (!string.IsNullOrWhiteSpace(request.Telefono))
            usuario.ActualizarTelefono(request.Telefono);

        // f. Guardar en BD
        _context.Users.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        // g. Domain Events se publican automáticamente aquí
        // UserRegistradoEvent se dispara

        return Result<Guid>.Success(usuario.Id);
    }
    catch (InvalidValueException ex)
    {
        return Result<Guid>.Failure(Error.Validation(ex.ErrorCode, ex.Message));
    }
    catch (BusinessRuleViolationException ex)
    {
        return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
    }
}

// 4. RESPONSE - Cliente recibe
HTTP/1.1 201 Created
Location: /api/usuarios/3fa85f64-5717-4562-b3fc-2c963f66afa6
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

---

### Caso de Uso 2: Autenticación con JWT

📘 **FLUJO EXPLICATIVO**

#### Flujo Completo

```
1. Cliente hace POST a /api/auth/login
   └─→ Body: { "email": "juan@gmail.com", "password": "Password123!" }

2. AuthController recibe la petición

3. Validar credenciales:
   a. Buscar usuario por email
      └─→ _usuarioRepository.ObtenerPorEmailAsync()
   b. Verificar usuario activo
   c. Verificar password
      └─→ _passwordHasher.VerifyHashedPassword()

4. Generar JWT Token
   └─→ _jwtTokenGenerator.GenerarToken(usuario)

5. Claims agregados al token:
   - Sub: UserId
   - Email: usuario.Email.Value
   - Role: usuario.Rol.ToString()
   - Name: usuario.NombreCompleto

6. Retornar token al cliente

7. Cliente usa token en requests subsecuentes
   └─→ Header: Authorization: Bearer {token}

8. ASP.NET Core valida token automáticamente
   └─→ [Authorize] attribute
```

---

## 📊 DIAGRAMAS Y VISUALIZACIONES

📘 **DIAGRAMAS EXPLICATIVOS (No implementar)**

### Diagrama de Entidad-Relación

```
┌─────────────────────────────────────────┐
│             User                      │
├─────────────────────────────────────────┤
│ Id: Guid (PK)                           │
│ NombreCompleto: string                  │
│ Email: string (Unique)                  │
│ PasswordHash: string                    │
│ Rol: RolUser (enum)                  │
│ Activo: bool                            │
│ Telefono: string (nullable)             │
│ AvatarUrl: string (nullable)            │
│ FechaCreacion: DateTime                 │
│ CreadoPor: string (nullable)            │
│ FechaModificacion: DateTime (nullable)  │
│ ModificadoPor: string (nullable)        │
└─────────────────────────────────────────┘
         │
         │ 1
         │
         │ *
┌────────▼──────────────────────────────┐
│         Solicitud                      │
│ ClienteId: Guid (FK)                   │
│ ProfesionalAsignadoId: Guid (FK)       │
└────────────────────────────────────────┘
         │
         │ *
         │
         │ 1
┌────────▼──────────────────────────────┐
│         Proyecto                       │
│ ClienteId: Guid (FK)                   │
│ ProfesionalId: Guid (FK)               │
└────────────────────────────────────────┘
```

### Diagrama de Secuencia - Crear User

📘 **DIAGRAMA EXPLICATIVO (No implementar)**

```
Cliente          Controller      MediatR      Handler         Domain          Database
   │                 │              │            │               │                │
   ├─POST /usuarios─►│              │            │               │                │
   │                 │              │            │               │                │
   │                 ├─Send(cmd)───►│            │               │                │
   │                 │              │            │               │                │
   │                 │              ├─Route────► │               │                │
   │                 │              │            │               │                │
   │                 │              │            ├─Create Email─►│                │
   │                 │              │            │               │                │
   │                 │              │            │               ├─Validate───┐  │
   │                 │              │            │               │            │  │
   │                 │              │            │               ◄────OK──────┘  │
   │                 │              │            │               │                │
   │                 │              │            ├─Crear User►│                │
   │                 │              │            │               │                │
   │                 │              │            │               ├─Validate───┐  │
   │                 │              │            │               │            │  │
   │                 │              │            │               ◄────OK──────┘  │
   │                 │              │            │               │                │
   │                 │              │            │               ├─RaiseDomainEvent
   │                 │              │            │               │                │
   │                 │              │            ├─SaveChanges──────────────────►│
   │                 │              │            │               │                │
   │                 │              │            │               │                ├─INSERT
   │                 │              │            │               │                │
   │                 │              │            ◄───────Result<Guid>────────────┤
   │                 │              │            │               │                │
   │                 │              ◄─Result────┤               │                │
   │                 │              │            │               │                │
   │                 ◄─Result───────┤            │               │                │
   │                 │              │            │               │                │
   ◄─201 Created────┤              │            │               │                │
   │   {id: guid}   │              │            │               │                │
```

---

## 📝 RESUMEN Y MEJORES PRÁCTICAS

### ✅ Patrones Utilizados

1. **Clean Architecture**: Separación de responsabilidades en capas
2. **CQRS**: Commands (escritura) y Queries (lectura) separados
3. **Mediator Pattern**: MediatR desacopla Controllers de Handlers
4. **Repository Pattern**: Abstracción de acceso a datos
5. **Domain Events**: Desacoplamiento de efectos secundarios
6. **Value Objects**: Email inmutable y validado
7. **Factory Method**: User.Crear() para creación controlada
8. **Result Pattern**: Manejo de errores sin excepciones en Application
9. **Specification Pattern**: Validaciones con FluentValidation

### 🎯 Principios SOLID Aplicados

- **S**ingle Responsibility: Cada clase tiene una responsabilidad
- **O**pen/Closed: Extensible mediante eventos y behaviors
- **L**iskov Substitution: Interfaces implementadas correctamente
- **I**nterface Segregation: Interfaces pequeñas y específicas
- **D**ependency Inversion: Domain no depende de Infrastructure

### 🔒 Seguridad

1. **Password Hashing**: ASP.NET Core Identity PasswordHasher
2. **JWT Authentication**: Tokens firmados y con expiración
3. **Authorization Policies**: Control granular por roles
4. **Email Único**: Constraint en base de datos
5. **Validación**: Múltiples capas (FluentValidation, Domain, EF)

### 📚 Recursos Adicionales

- Domain Layer: Ver `Guía-DConceptos-Parte-2.md`
- Application Layer: Ver `Guía-DConceptos-Parte-3.md`
- Infrastructure Layer: Ver `Guía-DConceptos-Parte-4.md`
- Presentation Layer: Ver `Guía-DConceptos-Parte-5.md`

---

**Última actualización:** Abril 1, 2026  
**Documento creado por:** GitHub Copilot  
**Basado en:** Sistema DConceptos - Clean Architecture

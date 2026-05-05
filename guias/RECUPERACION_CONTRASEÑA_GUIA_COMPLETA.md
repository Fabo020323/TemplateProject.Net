# 📘 GUÍA COMPLETA - RECUPERACIÓN DE CONTRASEÑA EN CLEAN ARCHITECTURE

> ⚠️ **IMPORTANTE**: Archivos marcados con ✅ deben ser implementados | 📘 son ejemplos explicativos

---

## 🎯 FLUJO DE NEGOCIO

#### F006-BE - Recuperación de contraseña

**Para qué es:**  
Permitir al usuario restablecer su contraseña cuando la ha olvidado de forma segura.

**Flujo:**

1. Usuario solicita recuperación proporcionando su email
2. Sistema valida formato del email
3. Sistema verifica que el usuario existe (sin revelar si existe o no - seguridad)
4. Sistema genera token único de recuperación con expiración (60 minutos)
5. Sistema almacena token en tabla `password_reset_tokens`
6. Sistema envía email con enlace de recuperación (incluye token)
7. Usuario hace clic en el enlace y accede al formulario de nueva contraseña
8. Usuario envía nueva contraseña y token
9. Sistema valida que el token existe y no ha expirado
10. Sistema valida formato de nueva contraseña (requisitos de seguridad)
11. Sistema hashea la nueva contraseña
12. Sistema actualiza contraseña en tabla `usuarios`
13. Sistema invalida/elimina el token usado
14. Sistema envía notificación de confirmación por email
15. Si aplica, sincroniza cambios con TC mediante F002-BE
16. Devuelve confirmación de éxito

**Interactúa con:**

- F002-BE (Sincronización con TC - si aplica)
- EmailService (Servicio de envío de emails)

**Interviene en:**

- Login/Autenticación
- Seguridad de cuentas
- Gestión de usuarios

---

## 📋 ÍNDICE

1. [Resumen de Archivos a Implementar](#resumen-de-archivos-a-implementar)
2. [Introducción y Panorama General](#introducción-y-panorama-general)
3. [DOMAIN LAYER - La Capa de Dominio](#domain-layer)
   - [Entidad PasswordResetToken](#entidad-passwordresettoken)
   - [Repository Interface](#repository-interface)
4. [APPLICATION LAYER - La Capa de Aplicación](#application-layer)
   - [Commands](#commands)
     - [RequestPasswordReset](#requestpasswordreset-command)
     - [ConfirmPasswordReset](#confirmpasswordreset-command)
   - [DTOs](#dtos)
   - [Validators](#validators)
5. [INFRASTRUCTURE LAYER - La Capa de Infraestructura](#infrastructure-layer)
   - [EF Core Configuration](#ef-core-configuration)
   - [Repository Implementation](#repository-implementation)
   - [DbContext Update](#dbcontext-update)
   - [Dependency Injection](#dependency-injection)
6. [PRESENTATION LAYER - La Capa de Presentación](#presentation-layer)
   - [Controllers](#controllers)
   - [Configuration](#configuration)
7. [Migración de Base de Datos](#migración-de-base-de-datos)
8. [Flujo Completo de Casos de Uso](#flujo-completo-de-casos-de-uso)
9. [Diagramas y Visualizaciones](#diagramas-y-visualizaciones)
10. [Testing y Validación](#testing-y-validación)
11. [Consideraciones de Seguridad](#consideraciones-de-seguridad)

---

## 📝 RESUMEN DE ARCHIVOS A IMPLEMENTAR

### ✅ DOMAIN LAYER (`src/DConceptos_APK.Domain/`)

#### Carpeta: `Entities/`

- ✅ `PasswordResetToken.cs` - Entidad para tokens de recuperación

#### Carpeta: `Repositories/`

- ✅ `IPasswordResetTokenRepository.cs` - Interface del repositorio

---

### ✅ APPLICATION LAYER (`src/DConceptos_APK.Application/`)

#### Carpeta: `Features/Users/Commands/RequestPasswordReset/`

- ✅ `RequestPasswordResetCommand.cs`
- ✅ `RequestPasswordResetValidator.cs`
- ✅ `RequestPasswordResetHandler.cs`

#### Carpeta: `Features/Users/Commands/ConfirmPasswordReset/`

- ✅ `ConfirmPasswordResetCommand.cs`
- ✅ `ConfirmPasswordResetValidator.cs`
- ✅ `ConfirmPasswordResetHandler.cs`

#### Carpeta: `DTOs/`

- ✅ `PasswordResetDtos.cs` - DTOs para requests y responses

---

### ✅ INFRASTRUCTURE LAYER (`src/DConceptos_APK.Infrastructure/`)

#### Carpeta: `Persistence/Configurations/`

- ✅ `PasswordResetTokenConfiguration.cs` - Configuración EF Core

#### Carpeta: `Repositories/`

- ✅ `PasswordResetTokenRepository.cs` - Implementación del repositorio

#### Carpeta: `Persistence/`

- ⚠️ `ApplicationDbContext.cs` - ACTUALIZAR (agregar DbSet)

#### Raíz:

- ⚠️ `DependencyInjection.cs` - ACTUALIZAR (registrar repositorio)

---

### ✅ PRESENTATION LAYER (`src/DConceptos_APK.WebApi/`)

#### Carpeta: `Controllers/`

- ⚠️ `AuthController.cs` - ACTUALIZAR (agregar 2 endpoints)

#### Raíz:

- ⚠️ `appsettings.json` - ACTUALIZAR (configuración de email)

---

## 🎯 INTRODUCCIÓN Y PANORAMA GENERAL

### ¿Qué es la Recuperación de Contraseña?

La funcionalidad de **recuperación de contraseña** permite a los usuarios restablecer su contraseña cuando la han olvidado, mediante un proceso seguro basado en tokens temporales enviados por email.

**Características de seguridad:**

- Tokens únicos (GUID) con alta entropía (128 bits)
- Expiración temporal (60 minutos)
- Un solo uso por token
- No revela si un usuario existe (prevención de enumeración)
- Validación de fortaleza de contraseña
- Notificaciones por email (solicitud + confirmación)

### Arquitectura General

```
┌─────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                        │
│  Controllers → AuthController                                │
│  POST /api/auth/forgot-password                             │
│  POST /api/auth/reset-password                              │
└─────────────────────┬───────────────────────────────────────┘
                      │ HTTP Requests/Responses
┌─────────────────────▼───────────────────────────────────────┐
│                   APPLICATION LAYER                          │
│  Commands → RequestPasswordReset, ConfirmPasswordReset      │
│  DTOs → ForgotPasswordRequestDto, ResetPasswordRequestDto   │
│  Validators → FluentValidation                              │
└─────────────────────┬───────────────────────────────────────┘
                      │ Orquestación
┌─────────────────────▼───────────────────────────────────────┐
│                     DOMAIN LAYER                             │
│  Entidad → PasswordResetToken                               │
│  Repository Interface → IPasswordResetTokenRepository       │
│  Métodos → Create(), IsValid(), MarkAsUsed()               │
└─────────────────────┬───────────────────────────────────────┘
                      │ Abstracción
┌─────────────────────▼───────────────────────────────────────┐
│                  INFRASTRUCTURE LAYER                        │
│  EF Configuration → PasswordResetTokenConfiguration         │
│  Repository → PasswordResetTokenRepository                  │
│  DbContext → ApplicationDbContext (DbSet agregado)          │
└─────────────────────┬───────────────────────────────────────┘
                      │ Persistencia
┌─────────────────────▼───────────────────────────────────────┐
│                     DATABASE                                 │
│  PostgreSQL → Tabla password_reset_tokens                   │
└─────────────────────────────────────────────────────────────┘
```

---

## 📦 DOMAIN LAYER

### 1. Entidad PasswordResetToken

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Entities/PasswordResetToken.cs`

```csharp
namespace DConceptos_APK.Domain.Entities;

using DConceptos_APK.Domain.Common;

/// <summary>
/// Entidad que representa un token de recuperación de contraseña.
/// </summary>
/// <remarks>
/// Ciclo de vida del token:
/// 1. Creado: Se genera cuando un usuario solicita recuperación
/// 2. Enviado: Se envía por email al usuario
/// 3. Usado: El usuario confirma nueva contraseña
/// 4. Expirado: Pasan más de 60 minutos desde creación
///
/// Reglas de negocio:
/// - Token debe ser único (GUID)
/// - Solo válido por 60 minutos
/// - Solo se puede usar una vez
/// - Al solicitar nuevo token, los anteriores se invalidan
/// - Token se elimina automáticamente con el usuario (cascade delete)
/// </remarks>
public sealed class PasswordResetToken : BaseEntity
{
    /// <summary>
    /// Token único generado (GUID convertido a string).
    /// </summary>
    public string Token { get; private set; } = string.Empty;

    /// <summary>
    /// ID del usuario asociado al token.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Fecha de creación del token (UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Fecha de expiración del token (CreatedAt + 60 minutos).
    /// </summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>
    /// Indica si el token ya fue usado.
    /// </summary>
    public bool IsUsed { get; private set; }

    /// <summary>
    /// Fecha en que se usó el token (null si no se ha usado).
    /// </summary>
    public DateTime? UsedAt { get; private set; }

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private PasswordResetToken()
    {
        // Requerido por EF Core
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private PasswordResetToken(
        Guid userId,
        string token,
        DateTime createdAt,
        DateTime expiresAt)
    {
        UserId = userId;
        Token = token;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        IsUsed = false;
        UsedAt = null;
    }

    /// <summary>
    /// Factory method para crear un nuevo token de recuperación.
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <param name="expirationMinutes">Minutos de validez (default: 60)</param>
    /// <returns>Nueva instancia de PasswordResetToken</returns>
    public static PasswordResetToken Create(Guid userId, int expirationMinutes = 60)
    {
        var now = DateTime.UtcNow;
        var token = Guid.NewGuid().ToString(); // Token único basado en GUID

        return new PasswordResetToken(
            userId: userId,
            token: token,
            createdAt: now,
            expiresAt: now.AddMinutes(expirationMinutes))
        {
            Id = Guid.NewGuid()
        };
    }

    /// <summary>
    /// Verifica si el token es válido para uso.
    /// </summary>
    /// <param name="currentTime">Tiempo actual para validación</param>
    /// <returns>True si el token no está usado y no ha expirado</returns>
    public bool IsValid(DateTime currentTime)
    {
        return !IsUsed && currentTime <= ExpiresAt;
    }

    /// <summary>
    /// Marca el token como usado.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si el token ya fue usado previamente.
    /// </exception>
    public void MarkAsUsed()
    {
        if (IsUsed)
            throw new InvalidOperationException("El token ya fue utilizado.");

        IsUsed = true;
        UsedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el token está expirado.
    /// </summary>
    /// <param name="currentTime">Tiempo actual</param>
    /// <returns>True si el tiempo actual supera la fecha de expiración</returns>
    public bool IsExpired(DateTime currentTime) => currentTime > ExpiresAt;

    /// <summary>
    /// Obtiene el tiempo restante antes de expiración.
    /// </summary>
    public TimeSpan GetRemainingTime(DateTime currentTime) =>
        ExpiresAt > currentTime ? ExpiresAt - currentTime : TimeSpan.Zero;
}
```

**📘 Ejemplo de uso:**

```csharp
// 1. Crear token para usuario
var userId = Guid.Parse("550e8400-e29b-41d4-a716-446655440000");
var token = PasswordResetToken.Create(userId, expirationMinutes: 60);

Console.WriteLine($"Token: {token.Token}"); // "123e4567-e89b-12d3-a456-426614174000"
Console.WriteLine($"Expira en: {token.GetRemainingTime(DateTime.UtcNow)}"); // "00:59:59"

// 2. Verificar validez
if (token.IsValid(DateTime.UtcNow))
{
    Console.WriteLine("Token válido - puede usarse");
}

// 3. Usar token
token.MarkAsUsed();
Console.WriteLine($"Token usado: {token.IsUsed}"); // true
Console.WriteLine($"Usado el: {token.UsedAt}"); // "2026-04-07 10:30:00"

// 4. Intentar reusar (lanza excepción)
try
{
    token.MarkAsUsed(); // ❌ Lanza InvalidOperationException
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message); // "El token ya fue utilizado."
}
```

---

### 2. Repository Interface

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Domain/Repositories/IPasswordResetTokenRepository.cs`

```csharp
namespace DConceptos_APK.Domain.Repositories;

using DConceptos_APK.Domain.Entities;

/// <summary>
/// Repositorio para gestión de tokens de recuperación de contraseña.
/// </summary>
public interface IPasswordResetTokenRepository
{
    /// <summary>
    /// Obtiene un token por su valor (string token).
    /// </summary>
    /// <param name="token">Token a buscar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Token encontrado o null</returns>
    Task<PasswordResetToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene tokens activos (no usados y no expirados) de un usuario.
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de tokens activos</returns>
    Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega un nuevo token al repositorio.
    /// </summary>
    /// <param name="token">Token a agregar</param>
    void Add(PasswordResetToken token);

    /// <summary>
    /// Actualiza un token existente (para marcarlo como usado).
    /// </summary>
    /// <param name="token">Token a actualizar</param>
    void Update(PasswordResetToken token);

    /// <summary>
    /// Invalida todos los tokens activos de un usuario.
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    Task InvalidateAllActiveTokensAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina tokens expirados de la base de datos (limpieza).
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación</param>
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}
```

---

## 📦 APPLICATION LAYER

### 1. DTOs

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DTOs/PasswordResetDtos.cs`

```csharp
namespace DConceptos_APK.Application.DTOs;

/// <summary>
/// DTO para solicitud de recuperación de contraseña.
/// </summary>
public record ForgotPasswordRequestDto(string Email);

/// <summary>
/// DTO para resetear contraseña con token.
/// </summary>
public record ResetPasswordRequestDto(
    string Token,
    string NewPassword,
    string ConfirmPassword);

/// <summary>
/// DTO de respuesta genérica para operaciones de password.
/// </summary>
public record PasswordOperationResponseDto(
    bool Success,
    string Message);
```

---

### 2. Commands

#### RequestPasswordReset Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/RequestPasswordReset/RequestPasswordResetCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para solicitar recuperación de contraseña.
/// </summary>
/// <param name="Email">Email del usuario</param>
public record RequestPasswordResetCommand(string Email) : IRequest<Result<string>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/RequestPasswordReset/RequestPasswordResetValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;

using FluentValidation;

/// <summary>
/// Validador para RequestPasswordResetCommand.
/// </summary>
public sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetCommand>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email no es válido")
            .MaximumLength(100).WithMessage("El email no puede exceder 100 caracteres");
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/RequestPasswordReset/RequestPasswordResetHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;

/// <summary>
/// Handler para procesar solicitudes de recuperación de contraseña.
/// </summary>
/// <remarks>
/// Flujo de ejecución:
/// 1. Valida formato de email
/// 2. Busca usuario (sin revelar si existe - seguridad)
/// 3. Invalida tokens previos del usuario
/// 4. Crea nuevo token (60 minutos)
/// 5. Guarda token en base de datos
/// 6. Envía email con link de recuperación
/// 7. Retorna mensaje genérico (sin revelar si email existe)
/// </remarks>
public sealed class RequestPasswordResetHandler
    : IRequestHandler<RequestPasswordResetCommand, Result<string>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IEmailService _emailService;
    private readonly IApplicationDbContext _context;

    public RequestPasswordResetHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IEmailService emailService,
        IApplicationDbContext context)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _emailService = emailService;
        _context = context;
    }

    public async Task<Result<string>> Handle(
        RequestPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validar formato de email
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
        {
            // Por seguridad, no revelamos si el email existe o no
            return Result<string>.Success(
                "Si el email existe, se enviará un link de recuperación.");
        }

        // 2. Buscar usuario por email
        var user = await _userRepository.GetByEmailAsync(
            emailResult.Value,
            cancellationToken);

        // 3. Si no existe el usuario, retornar mensaje genérico (seguridad)
        if (user == null)
        {
            // No revelamos que el usuario no existe para prevenir enumeración
            return Result<string>.Success(
                "Si el email existe, se enviará un link de recuperación.");
        }

        // 4. Verificar que el usuario esté activo
        if (!user.Activo)
        {
            // Usuario desactivado, no permitir recuperación
            return Result<string>.Success(
                "Si el email existe, se enviará un link de recuperación.");
        }

        // 5. Invalidar todos los tokens activos previos del usuario
        await _tokenRepository.InvalidateAllActiveTokensAsync(
            user.Id,
            cancellationToken);

        // 6. Crear nuevo token de recuperación (válido por 60 minutos)
        var passwordResetToken = PasswordResetToken.Create(
            user.Id,
            expirationMinutes: 60);

        // 7. Guardar token en base de datos
        _tokenRepository.Add(passwordResetToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 8. Enviar email con link de recuperación
        try
        {
            await _emailService.SendPasswordResetEmailAsync(
                user.Email.Value,
                passwordResetToken.Token);
        }
        catch (Exception)
        {
            // Log error but don't expose it to user
            // TODO: Implementar logging con ILogger
            // Por ahora, retornamos éxito para no revelar información
        }

        // 9. Retornar mensaje genérico de éxito
        return Result<string>.Success(
            "Si el email existe, se enviará un link de recuperación.");
    }
}
```

**📘 Ejemplo de flujo:**

```csharp
// Controller llama al handler via MediatR
var command = new RequestPasswordResetCommand("usuario@email.com");
var result = await _mediator.Send(command);

if (result.IsSuccess)
{
    // Siempre retorna 200 OK con mensaje genérico
    return Ok(new {
        success = true,
        message = result.Value
    });
}
```

---

#### ConfirmPasswordReset Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ConfirmPasswordReset/ConfirmPasswordResetCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para confirmar reseteo de contraseña con token.
/// </summary>
public record ConfirmPasswordResetCommand(
    string Token,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result<string>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ConfirmPasswordReset/ConfirmPasswordResetValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using FluentValidation;

/// <summary>
/// Validador para ConfirmPasswordResetCommand.
/// </summary>
/// <remarks>
/// Reglas de validación:
/// - Token: Requerido, formato GUID (36 caracteres)
/// - NewPassword:
///   * Mínimo 8 caracteres
///   * Al menos 1 mayúscula
///   * Al menos 1 minúscula
///   * Al menos 1 número
///   * Al menos 1 carácter especial
/// - ConfirmPassword: Debe coincidir con NewPassword
/// </remarks>
public sealed class ConfirmPasswordResetValidator
    : AbstractValidator<ConfirmPasswordResetCommand>
{
    public ConfirmPasswordResetValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("El token es requerido")
            .Length(36).WithMessage("El token no tiene un formato válido");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es requerida")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
            .Matches(@"[a-z]").WithMessage("La contraseña debe contener al menos una minúscula")
            .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número")
            .Matches(@"[\W_]").WithMessage("La contraseña debe contener al menos un carácter especial");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("La confirmación de contraseña es requerida")
            .Equal(x => x.NewPassword).WithMessage("Las contraseñas no coinciden");
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ConfirmPasswordReset/ConfirmPasswordResetHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para confirmar reseteo de contraseña.
/// </summary>
/// <remarks>
/// Flujo de ejecución:
/// 1. Busca token en base de datos
/// 2. Valida que token no esté usado ni expirado
/// 3. Obtiene usuario asociado al token
/// 4. Verifica que usuario esté activo
/// 5. Hashea nueva contraseña
/// 6. Actualiza password del usuario (dispara evento UserPasswordChangedEvent)
/// 7. Marca token como usado
/// 8. Persiste cambios
/// 9. Envía email de confirmación
/// 10. Retorna éxito
/// </remarks>
public sealed class ConfirmPasswordResetHandler
    : IRequestHandler<ConfirmPasswordResetCommand, Result<string>>
{
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IEmailService _emailService;
    private readonly IApplicationDbContext _context;

    public ConfirmPasswordResetHandler(
        IPasswordResetTokenRepository tokenRepository,
        IUserRepository userRepository,
        IPasswordService passwordService,
        IEmailService emailService,
        IApplicationDbContext context)
    {
        _tokenRepository = tokenRepository;
        _userRepository = userRepository;
        _passwordService = passwordService;
        _emailService = emailService;
        _context = context;
    }

    public async Task<Result<string>> Handle(
        ConfirmPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Buscar token en base de datos
        var resetToken = await _tokenRepository.GetByTokenAsync(
            request.Token,
            cancellationToken);

        if (resetToken == null)
        {
            return Result<string>.Failure(Error.Validation(
                "Token.Invalid",
                "El token de recuperación no es válido o ha expirado."));
        }

        // 2. Validar que el token no esté usado ni expirado
        if (!resetToken.IsValid(DateTime.UtcNow))
        {
            return Result<string>.Failure(Error.Validation(
                "Token.Expired",
                "El token de recuperación ha expirado. Solicita uno nuevo."));
        }

        // 3. Obtener usuario asociado al token
        var user = await _userRepository.GetByIdAsync(
            resetToken.UserId,
            cancellationToken);

        if (user == null)
        {
            return Result<string>.Failure(Error.NotFound(
                "User.NotFound",
                "Usuario no encontrado."));
        }

        // 4. Verificar que el usuario esté activo
        if (!user.Activo)
        {
            return Result<string>.Failure(Error.Validation(
                "User.Inactive",
                "La cuenta de usuario está desactivada."));
        }

        // 5. Hashear nueva contraseña
        var hashedPassword = _passwordService.HashPassword(request.NewPassword);

        // 6. Actualizar contraseña del usuario (método del dominio)
        user.ActualizarPassword(hashedPassword);

        // 7. Marcar token como usado
        resetToken.MarkAsUsed();

        // 8. Persistir cambios
        _userRepository.Update(user);
        _tokenRepository.Update(resetToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 9. Enviar email de confirmación (opcional pero recomendado)
        try
        {
            await _emailService.SendEmailAsync(
                user.Email.Value,
                "Contraseña actualizada",
                $"Hola {user.GetFullName()},<br><br>" +
                $"Tu contraseña ha sido actualizada exitosamente.<br><br>" +
                $"Si no realizaste este cambio, contacta a soporte inmediatamente.");
        }
        catch
        {
            // Error al enviar email, pero contraseña ya fue cambiada
            // TODO: Implementar logging
        }

        // 10. Retornar éxito
        return Result<string>.Success("Contraseña actualizada correctamente.");
    }
}
```

**📘 Ejemplo de flujo:**

```csharp
// Controller llama al handler via MediatR
var command = new ConfirmPasswordResetCommand(
    token: "123e4567-e89b-12d3-a456-426614174000",
    newPassword: "NewSecure123!",
    confirmPassword: "NewSecure123!");

var result = await _mediator.Send(command);

if (result.IsSuccess)
{
    return Ok(new {
        success = true,
        message = result.Value // "Contraseña actualizada correctamente."
    });
}
else
{
    return BadRequest(new {
        error = result.Error.Message
    });
}
```

---

## 📦 INFRASTRUCTURE LAYER

### 1. EF Core Configuration

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Persistence/Configurations/PasswordResetTokenConfiguration.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Persistence.Configurations;

using DConceptos_APK.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Configuración de entidad PasswordResetToken para EF Core.
/// </summary>
/// <remarks>
/// Configuraciones aplicadas:
/// - Tabla: password_reset_tokens (snake_case para PostgreSQL)
/// - Índice único en Token (búsqueda O(1))
/// - Índice en UserId (consultas por usuario)
/// - Índice compuesto para tokens activos (optimización)
/// - Relación con User (cascade delete)
/// </remarks>
public sealed class PasswordResetTokenConfiguration
    : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        // Nombre de tabla
        builder.ToTable("password_reset_tokens");

        // Primary Key
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever(); // Se genera en el código

        // Token - Índice único
        builder.Property(t => t.Token)
            .HasColumnName("token")
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.Token)
            .IsUnique()
            .HasDatabaseName("ix_password_reset_tokens_token");

        // UserId - Foreign Key
        builder.Property(t => t.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.HasIndex(t => t.UserId)
            .HasDatabaseName("ix_password_reset_tokens_user_id");

        // CreatedAt
        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        // ExpiresAt
        builder.Property(t => t.ExpiresAt)
            .HasColumnName("expires_at")
            .IsRequired();

        // Índice compuesto para consultas de tokens activos
        // Optimiza: WHERE user_id = ? AND is_used = false AND expires_at > NOW()
        builder.HasIndex(t => new { t.UserId, t.IsUsed, t.ExpiresAt })
            .HasDatabaseName("ix_password_reset_tokens_active");

        // IsUsed
        builder.Property(t => t.IsUsed)
            .HasColumnName("is_used")
            .IsRequired()
            .HasDefaultValue(false);

        // UsedAt (nullable)
        builder.Property(t => t.UsedAt)
            .HasColumnName("used_at")
            .IsRequired(false);

        // Relación con User (sin propiedad de navegación)
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade); // Si se elimina el usuario, se eliminan sus tokens
    }
}
```

**📘 SQL generado (aproximado):**

```sql
CREATE TABLE password_reset_tokens (
    id UUID PRIMARY KEY,
    token VARCHAR(100) UNIQUE NOT NULL,
    user_id UUID NOT NULL,
    created_at TIMESTAMP NOT NULL,
    expires_at TIMESTAMP NOT NULL,
    is_used BOOLEAN NOT NULL DEFAULT false,
    used_at TIMESTAMP NULL,

    CONSTRAINT fk_password_reset_tokens_users
        FOREIGN KEY (user_id)
        REFERENCES users(id)
        ON DELETE CASCADE
);

CREATE UNIQUE INDEX ix_password_reset_tokens_token ON password_reset_tokens(token);
CREATE INDEX ix_password_reset_tokens_user_id ON password_reset_tokens(user_id);
CREATE INDEX ix_password_reset_tokens_active ON password_reset_tokens(user_id, is_used, expires_at);
```

---

### 2. Repository Implementation

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Repositories/PasswordResetTokenRepository.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Repositories;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Implementación del repositorio de tokens de recuperación.
/// </summary>
public sealed class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetTokenRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PasswordResetToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return await _context.PasswordResetTokens
            .AsNoTracking() // Solo lectura - mejor performance
            .FirstOrDefaultAsync(t => t.Token == token, cancellationToken);
    }

    public async Task<IEnumerable<PasswordResetToken>> GetActiveTokensByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await _context.PasswordResetTokens
            .Where(t => t.UserId == userId && !t.IsUsed && t.ExpiresAt > now)
            .ToListAsync(cancellationToken);
    }

    public void Add(PasswordResetToken token)
    {
        _context.PasswordResetTokens.Add(token);
    }

    public void Update(PasswordResetToken token)
    {
        _context.PasswordResetTokens.Update(token);
    }

    public async Task InvalidateAllActiveTokensAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var activeTokens = await GetActiveTokensByUserIdAsync(userId, cancellationToken);

        foreach (var token in activeTokens)
        {
            token.MarkAsUsed();
            Update(token);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var expiredTokens = await _context.PasswordResetTokens
            .Where(t => t.ExpiresAt < now || t.IsUsed)
            .ToListAsync(cancellationToken);

        _context.PasswordResetTokens.RemoveRange(expiredTokens);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
```

---

### 3. DbContext Update

⚠️ **ACTUALIZACIÓN REQUERIDA**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Persistence/ApplicationDbContext.cs`

**Agregar esta línea después de los otros DbSets:**

```csharp
public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
```

**Y en el método `OnModelCreating`, agregar:**

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // ... configuraciones existentes ...
    modelBuilder.ApplyConfiguration(new UserConfiguration());

    // NUEVO: Agregar configuración de PasswordResetToken
    modelBuilder.ApplyConfiguration(new PasswordResetTokenConfiguration());

    base.OnModelCreating(modelBuilder);
}
```

---

### 4. Dependency Injection

⚠️ **ACTUALIZACIÓN REQUERIDA**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/DependencyInjection.cs`

**Agregar este registro en el método `AddInfrastructure`:**

```csharp
public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
{
    // ... código existente ...

    // Repositories
    services.AddScoped<IUserRepository, UserRepository>();
    // NUEVO: Agregar repositorio de tokens
    services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();

    // ... resto del código ...

    return services;
}
```

---

## 📦 PRESENTATION LAYER

### 1. Controllers

⚠️ **ACTUALIZACIÓN REQUERIDA**  
**Ubicación:** `src/DConceptos_APK.WebApi/Controllers/AuthController.cs`

**Agregar estos using statements al inicio:**

```csharp
using DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;
using DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;
using DConceptos_APK.Application.DTOs;
```

**Agregar estos dos métodos al final de la clase:**

```csharp
/// <summary>
/// Solicita recuperación de contraseña.
/// </summary>
/// <remarks>
/// Por seguridad, siempre retorna 200 OK sin revelar si el email existe.
/// Si el email existe y el usuario está activo, se enviará un email.
/// </remarks>
[HttpPost("forgot-password")]
[AllowAnonymous]
[ProducesResponseType(typeof(PasswordOperationResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
{
    var command = new RequestPasswordResetCommand(request.Email);
    var result = await _mediator.Send(command);

    if (result.IsFailure)
    {
        return BadRequest(new { message = result.Error.Message });
    }

    return Ok(new PasswordOperationResponseDto(
        Success: true,
        Message: result.Value
    ));
}

/// <summary>
/// Confirma reseteo de contraseña con token.
/// </summary>
/// <remarks>
/// Valida el token y actualiza la contraseña del usuario.
/// El token debe ser válido (no usado, no expirado).
/// La nueva contraseña debe cumplir requisitos de seguridad.
/// </remarks>
[HttpPost("reset-password")]
[AllowAnonymous]
[ProducesResponseType(typeof(PasswordOperationResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
{
    var command = new ConfirmPasswordResetCommand(
        request.Token,
        request.NewPassword,
        request.ConfirmPassword
    );

    var result = await _mediator.Send(command);

    if (result.IsFailure)
    {
        return BadRequest(new { message = result.Error.Message });
    }

    return Ok(new PasswordOperationResponseDto(
        Success: true,
        Message: result.Value
    ));
}
```

**📘 Ejemplo de uso desde frontend:**

```javascript
// 1. Solicitar recuperación
const response1 = await fetch("/api/auth/forgot-password", {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify({ email: "usuario@email.com" }),
});

const data1 = await response1.json();
console.log(data1.message); // "Si el email existe, se enviará un link de recuperación."

// 2. Usuario recibe email y hace clic en link
// Frontend muestra formulario para nueva contraseña

// 3. Confirmar nueva contraseña
const response2 = await fetch("/api/auth/reset-password", {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify({
    token: "123e4567-e89b-12d3-a456-426614174000",
    newPassword: "NewSecure123!",
    confirmPassword: "NewSecure123!",
  }),
});

const data2 = await response2.json();
console.log(data2.message); // "Contraseña actualizada correctamente."
```

---

### 2. Configuration

⚠️ **ACTUALIZACIÓN REQUERIDA**  
**Ubicación:** `src/DConceptos_APK.WebApi/appsettings.json`

**Agregar esta sección (si existe `SmtpSettings`, agregar `EmailSettings` como hermano):**

```json
{
  "Logging": { ... },
  "AllowedHosts": "*",
  "ConnectionStrings": { ... },
  "JwtSettings": { ... },
  "SmtpSettings": { ... },
  "EmailSettings": {
    "ResetPasswordBaseUrl": "https://localhost:5001/reset-password"
  }
}
```

**En producción, cambiar a la URL real:**

```json
"EmailSettings": {
  "ResetPasswordBaseUrl": "https://app.dconceptos.com/reset-password"
}
```

---

## 🗄️ MIGRACIÓN DE BASE DE DATOS

### Comandos para crear y aplicar migración

```powershell
# 1. Navegar a la carpeta de Infrastructure
cd src\DConceptos_APK.Infrastructure

# 2. Crear migración
dotnet ef migrations add AddPasswordResetTokenEntity --startup-project ..\DConceptos_APK.WebApi\DConceptos_APK.WebApi.csproj

# 3. Ver SQL que se generará (sin aplicar)
dotnet ef migrations script --startup-project ..\DConceptos_APK.WebApi\DConceptos_APK.WebApi.csproj

# 4. Aplicar migración a base de datos
dotnet ef database update --startup-project ..\DConceptos_APK.WebApi\DConceptos_APK.WebApi.csproj

# 5. Volver al root
cd ..\..
```

### Verificar en PostgreSQL

```sql
-- Ver tabla creada
\d password_reset_tokens

-- Ver índices
\di password_reset_tokens*

-- Ver todos los tokens (vacío inicialmente)
SELECT * FROM password_reset_tokens;

-- Verificar relación con users
SELECT
    prt.id,
    prt.token,
    prt.expires_at,
    prt.is_used,
    u.email
FROM password_reset_tokens prt
INNER JOIN users u ON prt.user_id = u.id;
```

---

## 🎯 FLUJO COMPLETO DE CASOS DE USO

### Caso de Uso 1: Solicitud de Recuperación

```
┌──────────┐
│ Usuario  │
└────┬─────┘
     │
     │ 1. Hace clic en "Olvidé mi contraseña"
     │
     ▼
┌────────────────────────────┐
│ Frontend (React/Vue/etc)   │
│ - Muestra formulario email │
└────────────┬───────────────┘
             │
             │ 2. POST /api/auth/forgot-password
             │    { email: "usuario@email.com" }
             ▼
┌────────────────────────────────────────────┐
│ AuthController.ForgotPassword()            │
│ - Recibe request                           │
│ - Crea RequestPasswordResetCommand         │
│ - Envía a MediatR                          │
└────────────┬───────────────────────────────┘
             │
             │ 3. MediatR Pipeline
             │    - LoggingBehavior
             │    - ValidationBehavior (FluentValidation)
             │    - PerformanceBehavior
             ▼
┌──────────────────────────────────────────────────┐
│ RequestPasswordResetHandler.Handle()             │
│ 1. Email.Create(email) - Validación             │
│ 2. GetByEmailAsync(email) - Busca usuario       │
│ 3. Si no existe → Mensaje genérico (seguridad)  │
│ 4. Si existe:                                    │
│    - InvalidateAllActiveTokensAsync(userId)      │
│    - PasswordResetToken.Create(userId, 60)       │
│    - Add(token)                                  │
│    - SaveChangesAsync()                          │
│    - SendPasswordResetEmailAsync(email, token)   │
│ 5. Return Success(msg genérico)                  │
└────────────┬─────────────────────────────────────┘
             │
             │ 4. Result<string>
             ▼
┌────────────────────────────┐
│ Controller                 │
│ - if IsSuccess → 200 OK    │
│ - Retorna DTO              │
└────────────┬───────────────┘
             │
             │ 5. HTTP 200 OK
             │    { success: true, message: "..." }
             ▼
┌────────────────────────────┐
│ Frontend                   │
│ - Muestra mensaje          │
│ - "Revisa tu email"        │
└────────────┬───────────────┘
             │
             │ 6. Usuario revisa email
             ▼
┌────────────────────────────────────────┐
│ Email                                  │
│ Asunto: "Recuperación de contraseña"  │
│ Contenido:                             │
│ - Link: https://app.com/reset?token=  │
│          123e4567-e89b-12d3-a456...    │
│ - Expira en 60 minutos                 │
└────────────────────────────────────────┘
```

---

### Caso de Uso 2: Confirmación de Nueva Contraseña

```
┌──────────┐
│ Usuario  │
└────┬─────┘
     │
     │ 1. Hace clic en link del email
     │
     ▼
┌────────────────────────────────────┐
│ Frontend                           │
│ - Extrae token de URL              │
│ - Muestra formulario password      │
│ - Campos: newPassword, confirm     │
└────────────┬───────────────────────┘
             │
             │ 2. POST /api/auth/reset-password
             │    {
             │      token: "123e4567...",
             │      newPassword: "NewSecure123!",
             │      confirmPassword: "NewSecure123!"
             │    }
             ▼
┌────────────────────────────────────────┐
│ AuthController.ResetPassword()         │
│ - Recibe request                       │
│ - Crea ConfirmPasswordResetCommand     │
│ - Envía a MediatR                      │
└────────────┬───────────────────────────┘
             │
             │ 3. MediatR Pipeline
             │    - ValidationBehavior
             │      * Token formato GUID (36 chars)
             │      * Password >= 8 chars
             │      * Password tiene mayúscula
             │      * Password tiene minúscula
             │      * Password tiene número
             │      * Password tiene especial
             │      * Passwords coinciden
             ▼
┌──────────────────────────────────────────────────┐
│ ConfirmPasswordResetHandler.Handle()             │
│ 1. GetByTokenAsync(token)                        │
│ 2. if token == null → Error "Token inválido"    │
│ 3. if !token.IsValid() → Error "Token expirado" │
│ 4. GetByIdAsync(token.UserId)                    │
│ 5. if !user.Activo → Error "Cuenta desactivada" │
│ 6. HashPassword(newPassword) - BCrypt           │
│ 7. user.ActualizarPassword(hash)                 │
│    - Publica UserPasswordChangedEvent            │
│ 8. token.MarkAsUsed()                            │
│ 9. Update(user) + Update(token)                  │
│ 10. SaveChangesAsync()                           │
│ 11. SendEmailAsync(confirmación)                 │
│ 12. Return Success("Password actualizada")       │
└────────────┬─────────────────────────────────────┘
             │
             │ 4. Result<string>
             ▼
┌────────────────────────────┐
│ Controller                 │
│ - if IsSuccess → 200 OK    │
│ - if IsFailure → 400 Bad   │
└────────────┬───────────────┘
             │
             │ 5. HTTP 200 OK
             │    { success: true, message: "..." }
             ▼
┌────────────────────────────┐
│ Frontend                   │
│ - Muestra mensaje éxito    │
│ - Redirige a login         │
└────────────┬───────────────┘
             │
             │ 6. Usuario hace login con nueva password
             ▼
┌────────────────────────────┐
│ POST /api/auth/login       │
│ - Autentica con nueva pass │
│ - Genera JWT               │
│ - Return token             │
└────────────────────────────┘
```

---

## 📊 DIAGRAMAS Y VISUALIZACIONES

### Diagrama de Entidades (ER)

```
┌─────────────────────────────────┐       ┌──────────────────────────────────┐
│          USERS                  │       │   PASSWORD_RESET_TOKENS          │
├─────────────────────────────────┤       ├──────────────────────────────────┤
│ id (PK, UUID)                   │◄──────│ id (PK, UUID)                    │
│ email (UK, VARCHAR)             │  1:N  │ token (UK, VARCHAR) - GUID       │
│ password_hash (VARCHAR)         │       │ user_id (FK, UUID) ──────────────┘
│ nombre_completo (VARCHAR)       │       │ created_at (TIMESTAMP)           │
│ rol_user (INT)                  │       │ expires_at (TIMESTAMP)           │
│ activo (BOOLEAN)                │       │ is_used (BOOLEAN)                │
│ telefono (VARCHAR, NULL)        │       │ used_at (TIMESTAMP, NULL)        │
│ avatar_url (VARCHAR, NULL)      │       └──────────────────────────────────┘
│ created_at (TIMESTAMP)          │
│ updated_at (TIMESTAMP)          │
└─────────────────────────────────┘

Relación: Un User puede tener muchos PasswordResetTokens (1:N)
Cascade Delete: Si se elimina User, se eliminan sus tokens
```

---

### Estados del Token

```
ESTADOS DE UN TOKEN:

┌─────────────────────────────────────────────────────────────┐
│ Estado          │ is_used │ expires_at  │ Puede usarse?    │
├─────────────────┼─────────┼─────────────┼──────────────────┤
│ Creado          │ false   │ >= Now      │ ✅ Sí            │
│ Enviado         │ false   │ >= Now      │ ✅ Sí            │
│ Usado           │ true    │ cualquiera  │ ❌ No            │
│ Expirado        │ false   │ < Now       │ ❌ No            │
│ Invalidado      │ true    │ cualquiera  │ ❌ No            │
└─────────────────┴─────────┴─────────────┴──────────────────┘

TRANSICIONES:

    [Creado] ──────────> [Enviado]
       │                    │
       │                    ├──────> [Usado]
       │                    │
       │                    └──────> [Expirado] (60+ min)
       │
       └─────────────────> [Invalidado] (nuevo token solicitado)

TIMELINE:

Tiempo (min)    0         15         30         45         60       75
                │         │          │          │          │        │
Token creado    ●─────────────────────────────────────────>│
                │                                          │
Válido para uso ├──────────────────────────────────────────┤
                │                                          ●  Expira
                                                           │
Usuario puede   ✅        ✅         ✅         ✅         ✅       ❌
usar token
```

---

### Flujo de Seguridad

```
MEDIDAS DE SEGURIDAD IMPLEMENTADAS:

1. NO ENUMERACIÓN DE USUARIOS
   ┌─────────────────────────────────────────┐
   │ Email no existe → Msg genérico (200 OK) │
   │ Email existe    → Msg genérico (200 OK) │
   └─────────────────────────────────────────┘
   ✅ Previene saber qué emails están registrados

2. TOKENS ÚNICOS
   Token = GUID → 128 bits de entropía
   ✅ 2^128 combinaciones posibles

3. EXPIRACIÓN TEMPORAL
   Válido por 60 minutos
   ✅ Ventana de tiempo limitada

4. UN SOLO USO
   MarkAsUsed() → is_used = true
   ✅ Token no reutilizable

5. INVALIDACIÓN DE PREVIOS
   Al solicitar nuevo → InvalidateAllActiveTokens()
   ✅ Solo el token más reciente es válido

6. PASSWORD STRENGTH
   Regex validation:
   - Mínimo 8 caracteres
   - Al menos 1 mayúscula
   - Al menos 1 minúscula
   - Al menos 1 número
   - Al menos 1 especial
   ✅ Passwords seguras

7. HTTPS OBLIGATORIO
   Tokens transmitidos por HTTPS
   ✅ Previene man-in-the-middle

8. BCRYPT HASHING
   PasswordService → BCrypt
   ✅ Hash robusto

9. EMAIL CONFIRMACIÓN
   Notifica cambio de password
   ✅ Detecta accesos no autorizados
```

---

## ✅ TESTING Y VALIDACIÓN

### Casos de Prueba

| #   | Escenario                 | Input                        | Resultado Esperado         |
| --- | ------------------------- | ---------------------------- | -------------------------- |
| 1   | Email válido existente    | `email: "test@test.com"`     | 200 OK + Email enviado     |
| 2   | Email válido NO existente | `email: "noexiste@test.com"` | 200 OK + Mensaje genérico  |
| 3   | Email formato inválido    | `email: "invalid-email"`     | 400 BadRequest             |
| 4   | Token válido              | Token recién generado        | 200 OK + Password cambiada |
| 5   | Token expirado            | Token > 60 min               | 400 BadRequest             |
| 6   | Token ya usado            | Token usado previamente      | 400 BadRequest             |
| 7   | Token inválido            | Token aleatorio              | 400 BadRequest             |
| 8   | Passwords no coinciden    | `new != confirm`             | 400 BadRequest             |
| 9   | Password débil            | `password: "123"`            | 400 BadRequest             |
| 10  | Usuario desactivado       | `user.Activo = false`        | 200 OK + No enviar email   |

### Testing con PowerShell (Invoke-RestMethod)

**Test 1: Solicitar Recuperación**

```powershell
$body = @{
    email = "faboale020323@gmail.com"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/auth/forgot-password" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

**Test 2: Resetear Contraseña**

```powershell
$body = @{
    token = "[TOKEN_FROM_EMAIL]"
    newPassword = "NewSecure123!"
    confirmPassword = "NewSecure123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/auth/reset-password" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

**Test 3: Login con Nueva Contraseña**

```powershell
$body = @{
    email = "faboale020323@gmail.com"
    password = "NewSecure123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

---

## 🔒 CONSIDERACIONES DE SEGURIDAD

### Vectores de Ataque Mitigados

```
┌─────────────────────────────────────────────────────────────┐
│ VECTOR DE ATAQUE              │ MITIGACIÓN IMPLEMENTADA      │
├───────────────────────────────┼──────────────────────────────┤
│ Enumeración de usuarios       │ Mensaje genérico siempre     │
│ Brute force de tokens         │ GUID (2^128 combinaciones)   │
│ Token reuse                   │ MarkAsUsed() + validación    │
│ Passwords débiles             │ Regex validation             │
│ Man-in-the-middle             │ HTTPS obligatorio            │
│ Token flooding                │ Invalidación de previos      │
│ Token sin expiración          │ ExpiresAt = 60 minutos       │
│ Rainbow tables                │ BCrypt hashing               │
└───────────────────────────────┴──────────────────────────────┘
```

### Recomendaciones Adicionales (Futuras)

1. **Rate Limiting** - Limitar intentos de forgot-password por IP (ej: 3 intentos cada 15 minutos)
2. **Captcha** - Agregar reCAPTCHA en formulario de frontend
3. **Background Job** - Cleanup automático de tokens expirados (ej: tarea diaria)
4. **Logging** - Auditoría completa de intentos de recuperación
5. **2FA** - Two-Factor Authentication opcional para usuarios sensitivos
6. **Email Templates** - Diseño profesional con Razor/Templating
7. **Internacionalización** - Mensajes en múltiples idiomas

---

## 📚 RESUMEN DE IMPLEMENTACIÓN

### Archivos Totales

```
NUEVOS (11):
✅ PasswordResetToken.cs
✅ IPasswordResetTokenRepository.cs
✅ PasswordResetTokenRepository.cs
✅ PasswordResetTokenConfiguration.cs
✅ PasswordResetDtos.cs
✅ RequestPasswordResetCommand.cs
✅ RequestPasswordResetValidator.cs
✅ RequestPasswordResetHandler.cs
✅ ConfirmPasswordResetCommand.cs
✅ ConfirmPasswordResetValidator.cs
✅ ConfirmPasswordResetHandler.cs

ACTUALIZADOS (4):
⚠️ ApplicationDbContext.cs
⚠️ DependencyInjection.cs
⚠️ AuthController.cs
⚠️ appsettings.json

MIGRACIONES (1):
📋 AddPasswordResetTokenEntity
```

### Tiempo Estimado de Implementación

| Fase                 | Tiempo                 |
| -------------------- | ---------------------- |
| Domain Layer         | 15 min                 |
| Infrastructure Layer | 20 min                 |
| Database Migration   | 10 min                 |
| Application Layer    | 30 min                 |
| WebApi Layer         | 15 min                 |
| Testing              | 20 min                 |
| **TOTAL**            | **110 min (~2 horas)** |

### Checklist de Implementación

- [ ] Leer esta guía completa
- [ ] Crear archivos de Domain Layer
- [ ] Compilar Domain: `dotnet build src\DConceptos_APK.Domain`
- [ ] Crear archivos de Infrastructure Layer
- [ ] Actualizar ApplicationDbContext y DependencyInjection
- [ ] Compilar Infrastructure
- [ ] Crear y aplicar migración
- [ ] Verificar tabla en PostgreSQL
- [ ] Crear archivos de Application Layer
- [ ] Compilar Application
- [ ] Actualizar AuthController y appsettings.json
- [ ] Compilar WebApi
- [ ] Compilar solución completa
- [ ] Ejecutar aplicación
- [ ] Probar en Swagger: forgot-password
- [ ] Verificar email recibido
- [ ] Probar en Swagger: reset-password
- [ ] Probar login con nueva contraseña
- [ ] Validar casos de error

---

**Documento generado el:** 7 de abril, 2026  
**Versión:** 1.0  
**Autor:** Asistente de IA - GitHub Copilot

---

> ✅ **FIN DE LA GUÍA COMPLETA**  
> Esta guía proporciona todo lo necesario para implementar la funcionalidad de recuperación de contraseña siguiendo Clean Architecture y las mejores prácticas de seguridad.

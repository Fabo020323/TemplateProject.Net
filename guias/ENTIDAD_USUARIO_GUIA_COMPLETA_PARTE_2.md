# 📘 GUÍA COMPLETA - ENTIDAD USUARIO EN CLEAN ARCHITECTURE - PARTE 2

> 🔗 **Continuación de:** [ENTIDAD_USUARIO_GUIA_COMPLETA.md](ENTIDAD_USUARIO_GUIA_COMPLETA.md)

> ⚠️ **PREREQUISITO**: Haber leído e implementado la Parte 1

---

## 📋 ÍNDICE DE LA PARTE 2

1. [Commands Adicionales de Usuario](#commands-adicionales-de-usuario)
   - UpdateUser
   - ChangeUserRole
   - DeactivateUser
   - ActivateUser
   - ChangePassword
   - **Login** ⭐ NUEVO
   - **DeleteUser** ⭐ NUEVO
2. [Queries Adicionales](#queries-adicionales)
   - GetUsers (con paginación)
   - GetUserByEmail
   - GetProfessionalsAvailable
   - **GetById** ⭐ NUEVO
3. [MediatR Behaviors](#mediatr-behaviors)
4. [Common Models](#common-models)
   - PaginatedList
5. [Common Exceptions](#common-exceptions)
   - ValidationException
6. [DTOs Completos](#dtos-completos)
7. [AutoMapper Mappings Completo](#automapper-mappings-completo)
8. [Interfaces de Application](#interfaces-de-application)
   - ICurrentUserService
   - IDateTime
   - IJwtTokenGenerator
9. [Servicios de Infrastructure](#servicios-de-infrastructure)
   - CurrentUserService
   - DateTimeService
   - JwtTokenGenerator
10. [Controllers Completos](#controllers-completos)
11. [Configuración y Startup](#configuracion-y-startup)
    - Program.cs
    - DependencyInjection Application
    - DependencyInjection Infrastructure
12. [Middleware](#middleware)
    - ExceptionHandlingMiddleware
13. [Casos de Uso End-to-End](#casos-de-uso-end-to-end)

---

## 📝 COMMANDS ADICIONALES DE USUARIO

### 1. UpdateUser Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/UpdateUser/UpdateUserCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUser;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para actualizar información de un usuario existente.
/// </summary>
public sealed record UpdateUserCommand(
    Guid UserId,
    string CompleteName,
    string? Telefono,
    string? AvatarUrl) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/UpdateUser/UpdateUserCommandValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUser;

using FluentValidation;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID del usuario es requerido");

        RuleFor(x => x.CompleteName)
            .NotEmpty().WithMessage("El nombre completo es requerido")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Telefono)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Telefono));

        RuleFor(x => x.AvatarUrl)
            .MaximumLength(500).WithMessage("La URL del avatar no puede exceder 500 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl));
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/UpdateUser/UpdateUserCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            // 2. Actualizar información
            user.UpdateProfile(request.CompleteName, request.Telefono, request.AvatarUrl);

            // 3. Guardar cambios
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (InvalidValueException ex)
        {
            return Result<Guid>.Failure(Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 2. ChangeUserRole Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangeUserRole/ChangeUserRoleCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangeUserRole;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Command para cambiar el rol de un usuario.
/// </summary>
public sealed record ChangeUserRoleCommand(
    Guid UserId,
    RolUser NewRole) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangeUserRole/ChangeUserRoleCommandValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangeUserRole;

using DConceptos_APK.Domain.Enums;
using FluentValidation;

public sealed class ChangeUserRoleCommandValidator : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID del usuario es requerido");

        RuleFor(x => x.NewRole)
            .IsInEnum().WithMessage("El rol especificado no es válido")
            .NotEqual(RolUser.SuperAdmin)
                .WithMessage("No se puede asignar el rol de SuperAdmin");
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangeUserRole/ChangeUserRoleCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangeUserRole;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class ChangeUserRoleCommandHandler
    : IRequestHandler<ChangeUserRoleCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public ChangeUserRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            // 2. Cambiar rol (lanza excepción si es inválido)
            user.ChangeRole(request.NewRole);

            // 3. Guardar cambios (publica UserRolCambiadoEvent)
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 3. DeactivateUser Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/DeactivateUser/DeactivateUserCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.DeactivateUser;

using DConceptos_APK. Application.Common;
using MediatR;

/// <summary>
/// Command para desactivar un usuario.
/// </summary>
public sealed record DeactivateUserCommand(Guid UserId) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/DeactivateUser/DeactivateUserCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.DeactivateUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class DeactivateUserCommandHandler
    : IRequestHandler<DeactivateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public DeactivateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(
        DeactivateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            user.Deactivate();

            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 4. ActivateUser Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ActivateUser/ActivateUserCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ActivateUser;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para activar un usuario desactivado.
/// </summary>
public sealed record ActivateUserCommand(Guid UserId) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ActivateUser/ActivateUserCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ActivateUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class ActivateUserCommandHandler
    : IRequestHandler<ActivateUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public ActivateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(
        ActivateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            user.Activate();

            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 5. ChangePassword Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangePassword/ChangePasswordCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para cambiar la contraseña de un usuario.
/// </summary>
public sealed record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangePassword/ChangePasswordCommandValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

using FluentValidation;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID del usuario es requerido");

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("La contraseña actual es requerida");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La contraseña nueva es requerida")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres")
            .NotEqual(x => x.CurrentPassword)
                .WithMessage("La nueva contraseña debe ser diferente a la actual");
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/ChangePassword/ChangePasswordCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class ChangePasswordCommandHandler
    : IRequestHandler<ChangePasswordCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService;

    public ChangePasswordCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<Result<Guid>> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            // 2. Verificar contraseña actual
            var isCurrentPasswordValid = _passwordService.VerifyPassword(
                user.PasswordHash,
                request.CurrentPassword);

            if (!isCurrentPasswordValid)
                return Result<Guid>.Failure(
                    Error.Validation("INVALID_CURRENT_PASSWORD",
                        "La contraseña actual es incorrecta"));

            // 3. Hashear nueva contraseña
            var newPasswordHash = _passwordService.HashPassword(request.NewPassword);

            // 4. Actualizar contraseña
            user.UpdatePassword(newPasswordHash);

            // 5. Guardar cambios (publica UserPasswordCambiadoEvent)
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (InvalidValueException ex)
        {
            return Result<Guid>.Failure(Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

---

### 6. Login Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/Login/LoginCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.Login;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para autenticar un usuario y generar token JWT.
/// </summary>
public sealed record LoginCommand(
    string Email,
    string Password) : IRequest<Result<LoginResponse>>;

/// <summary>
/// Respuesta del comando de login con token JWT.
/// </summary>
public sealed record LoginResponse(
    string Token,
    Guid UserId,
    string Email,
    RolUser Role,
    DateTime ExpiresAt);
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/Login/LoginCommandValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.Login;

using FluentValidation;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email no es válido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}
```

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
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IDateTime _dateTime;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService,
        IJwtTokenGenerator jwtGenerator,
        IDateTime dateTime)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtGenerator = jwtGenerator;
        _dateTime = dateTime;
    }

    public async Task<Result<LoginResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Email value object
        var email = Email.Create(request.Email);

        // 2. Buscar usuario por email
        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Email.Value == email.Value,
                cancellationToken);

        if (user == null)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized("LOGIN_FAILED",
                    "Email o contraseña incorrectos"));

        // 3. Verificar contraseña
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
        user.RecordLastLogin(_dateTime.UtcNow);
        await _context.SaveChangesAsync(cancellationToken);

        // 7. Retornar respuesta con token
        var response = new LoginResponse(
            Token: token,
            UserId: user.Id,
            Email: user.Email.Value,
            Role: user.Rol,
            ExpiresAt: _dateTime.UtcNow.AddHours(24));

        return Result<LoginResponse>.Success(response);
    }
}
```

---

### 7. DeleteUser Command

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/DeleteUser/DeleteUserCommand.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Commands.DeleteUser;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para eliminar permanentemente un usuario (hard delete).
/// PRECAUCIÓN: Esta operación es irreversible.
/// Considerar usar DeactivateUserCommand para soft delete.
/// </summary>
public sealed record DeleteUserCommand(Guid UserId) : IRequest<Result<Guid>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Commands/DeleteUser/DeleteUserCommandHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features/Users/Commands/DeleteUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class DeleteUserCommandHandler
    : IRequestHandler<DeleteUserCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public DeleteUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
                return Result<Guid>.Failure(
                    Error.NotFound("USER_NOT_FOUND", "Usuario no encontrado"));

            // 2. Validar que no sea SuperAdmin (regla de negocio)
            if (user.Rol == RolUser.SuperAdmin)
                return Result<Guid>.Failure(
                    Error.BusinessRule("CANNOT_DELETE_SUPERADMIN",
                        "No se puede eliminar un SuperAdmin"));

            // 3. Verificar que no tenga dependencias activas
            var hasActiveDependencies = await _context.Proyectos
                .AnyAsync(p => p.ResponsableId == user.Id && p.Estado != EstadoProyecto.Cancelado,
                    cancellationToken);

            if (hasActiveDependencies)
                return Result<Guid>.Failure(
                    Error.BusinessRule("USER_HAS_DEPENDENCIES",
                        "El usuario tiene proyectos activos asignados. Desactívelo en lugar de eliminarlo."));

            // 4. Eliminar usuario permanentemente
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
    }
}
```

**📝 Nota sobre Delete vs Deactivate:**

```
🔴 DeleteUser (Hard Delete):
- Elimina permanentemente el registro de la base de datos
- Irreversible
- Solo usar cuando realmente sea necesario
- Validar dependencias antes de eliminar

🟡 DeactivateUser (Soft Delete):
- Marca usuario como Activo = false
- Reversible con ActivateUser
- Mantiene integridad referencial
- RECOMENDADO para la mayoría de casos
```

---

## 🔍 QUERIES ADICIONALES

### 1. GetUsers Query (con paginación)

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetUsers/GetUsersQuery.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetUsers;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Query para obtener usuarios con filtros y paginación.
/// </summary>
public sealed record GetUsersQuery(
    RolUser? RoleFilter = null,
    bool? ActiveFilter = null,
    string? SearchTerm = null,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<Result<PaginatedList<UserDto>>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetUsers/GetUsersQueryHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetUsers;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, Result<PaginatedList<UserDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUsersQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<UserDto>>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Query base
        var query = _context.Users.AsQueryable();

        // 2. Aplicar filtros
        if (request.RoleFilter.HasValue)
        {
            query = query.Where(u => u.Rol == request.RoleFilter.Value);
        }

        if (request.ActiveFilter.HasValue)
        {
            query = query.Where(u => u.Activo == request.ActiveFilter.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(u =>
                u.NombreCompleto.ToLower().Contains(searchTerm) ||
                u.Email.Value.ToLower().Contains(searchTerm));
        }

        // 3. Ordenar por fecha de creación descendente
        query = query.OrderByDescending(u => u.CreatedAt);

        // 4. Proyectar a DTO y paginar
        var paginatedUsers = await query
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);

        return Result<PaginatedList<UserDto>>.Success(paginatedUsers);
    }
}

// Extension method para paginación
public static class QueryableExtensions
{
    public static async Task<PaginatedList<T>> PaginatedListAsync<T>(
        this IQueryable<T> queryable,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await PaginatedList<T>.CreateAsync(
            queryable,
            pageNumber,
            pageSize,
            cancellationToken);
    }
}
```

---

### 2. GetUserByEmail Query

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetUserByEmail/GetUserByEmailQuery.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetUserByEmail;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para buscar un usuario por email.
/// </summary>
public sealed record GetUserByEmailQuery(string Email) : IRequest<Result<UserDto>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetUserByEmail/GetUserByEmailQueryHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetUserByEmail;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class GetUserByEmailQueryHandler
    : IRequestHandler<GetUserByEmailQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserByEmailQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<UserDto>> Handle(
        GetUserByEmailQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Email.Value == request.Email,
                cancellationToken);

        if (user == null)
            return Result<UserDto>.Failure(
                Error.NotFound("USER_NOT_FOUND",
                    $"No se encontró usuario con email {request.Email}"));

        var userDto = _mapper.Map<UserDto>(user);

        return Result<UserDto>.Success(userDto);
    }
}
```

---

### 3. GetProfessionalsAvailable Query

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetProfessionalsAvailable/GetProfessionalsAvailableQuery.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetProfessionalsAvailable;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener profesionales técnicos disponibles.
/// </summary>
public sealed record GetProfessionalsAvailableQuery()
    : IRequest<Result<List<UserDto>>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetProfessionalsAvailable/GetProfessionalsAvailableQueryHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetProfessionalsAvailable;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class GetProfessionalsAvailableQueryHandler
    : IRequestHandler<GetProfessionalsAvailableQuery, Result<List<UserDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProfessionalsAvailableQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<UserDto>>> Handle(
        GetProfessionalsAvailableQuery request,
        CancellationToken cancellationToken)
    {
        var professionals = await _context.Users
            .Where(u => u.Rol == RolUser.ProfesionalTecnico && u.Activo)
            .OrderBy(u => u.NombreCompleto)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Result<List<UserDto>>.Success(professionals);
    }
}
```

---

### 4. GetById Query

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetById/GetByIdQuery.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetById;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;

/// <summary>
/// Query para obtener un usuario por su ID.
/// </summary>
public sealed record GetByIdQuery(Guid UserId) : IRequest<Result<UserDto>>;
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetById/GetByIdQueryValidator.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetById;

using FluentValidation;

public sealed class GetByIdQueryValidator : AbstractValidator<GetByIdQuery>
{
    public GetByIdQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID del usuario es requerido");
    }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Features/Users/Queries/GetById/GetByIdQueryHandler.cs`

```csharp
namespace DConceptos_APK.Application.Features.Users.Queries.GetById;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

public sealed class GetByIdQueryHandler
    : IRequestHandler<GetByIdQuery, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetByIdQueryHandler(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<UserDto>> Handle(
        GetByIdQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Buscar usuario por ID
        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Id == request.UserId,
                cancellationToken);

        // 2. Validar que exista
        if (user == null)
            return Result<UserDto>.Failure(
                Error.NotFound("USER_NOT_FOUND",
                    $"No se encontró usuario con ID {request.UserId}"));

        // 3. Mapear a DTO
        var userDto = _mapper.Map<UserDto>(user);

        return Result<UserDto>.Success(userDto);
    }
}
```

**📖 Ejemplo de uso:**

```csharp
// En un Controller o servicio
var query = new GetByIdQuery(userId);
var result = await _mediator.Send(query);

if (result.IsFailure)
{
    // Manejar error (usuario no encontrado)
    return NotFound(new { error = result.Error });
}

// Usuario encontrado
var userDto = result.Value;
return Ok(userDto);
```

---

## 🔧 MEDIATR BEHAVIORS

Los Behaviors son middleware en el pipeline de MediatR que se ejecutan antes/después de cada Handler.

### 1. ValidationBehavior

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Behaviors/ValidationBehavior.cs`

```csharp
namespace DConceptos_APK.Application.Common.Behaviors;

using FluentValidation;
using MediatR;

/// <summary>
/// Behavior que valida automáticamente todos los commands/queries
/// usando FluentValidation antes de ejecutar el handler.
/// </summary>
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
        // Si no hay validadores, continuar
        if (!_validators.Any())
        {
            return await next();
        }

        // Crear contexto de validación
        var context = new ValidationContext<TRequest>(request);

        // Ejecutar todas las validaciones en paralelo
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

---

### 2. LoggingBehavior

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Behaviors/LoggingBehavior.cs`

```csharp
namespace DConceptos_APK.Application.Common.Behaviors;

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

/// <summary>
/// Behavior que registra cada request y su tiempo de ejecución.
/// </summary>
public class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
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

        _logger.LogInformation(
            "Ejecutando {RequestName} {@Request}",
            requestName,
            request);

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

---

### 3. TransactionBehavior

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Behaviors/TransactionBehavior.cs`

```csharp
namespace DConceptos_APK.Application.Common.Behaviors;

using DConceptos_APK.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Behavior que envuelve cada Command en una transacción.
/// Si el handler falla, se hace rollback automáticamente.
/// </summary>
public class TransactionBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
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
        var requestName = typeof(TRequest).Name;
        var isCommand = requestName.EndsWith("Command");

        if (!isCommand)
        {
            return await next();
        }

        // Crear transacción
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

---

### Registro de Behaviors en DI

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DependencyInjection.cs`

```csharp
namespace DConceptos_APK.Application;

using DConceptos_APK.Application.Common.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Registrar MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            // Registrar behaviors EN ORDEN de ejecución
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        });

        // Registrar FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);

        // Registrar AutoMapper
        services.AddAutoMapper(assembly);

        return services;
    }
}
```

---

## � COMMON MODELS

### PaginatedList - Lista Paginada Genérica

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Models/PaginatedList.cs`

```csharp
namespace DConceptos_APK.Application.Common.Models;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// Lista paginada genérica para queries que retornan colecciones.
/// </summary>
/// <typeparam name="T">Tipo de elementos en la lista</typeparam>
public class PaginatedList<T>
{
    /// <summary>
    /// Elementos de la página actual.
    /// </summary>
    public List<T> Items { get; set; }

    /// <summary>
    /// Total de elementos en todas las páginas.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Número de página actual (base 1).
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Total de páginas disponibles.
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Indica si existe una página anterior.
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Indica si existe una página siguiente.
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Constructor para crear una lista paginada.
    /// </summary>
    public PaginatedList(List<T> items, int totalCount, int pageNumber, int totalPages)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        TotalPages = totalPages;
    }

    /// <summary>
    /// Crea una lista paginada desde un IQueryable de forma asíncrona.
    /// </summary>
    /// <param name="source">Query source</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada</returns>
    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Obtener total de elementos
        var totalCount = await source.CountAsync(cancellationToken);

        // Obtener elementos de la página actual
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Calcular total de páginas
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PaginatedList<T>(items, totalCount, pageNumber, totalPages);
    }
}
```

**📖 Ejemplo de uso:**

```csharp
// En un QueryHandler
var query = _context.Users
    .Where(u => u.Activo)
    .OrderBy(u => u.NombreCompleto);

var paginatedUsers = await PaginatedList<UserDto>
    .CreateAsync(query, pageNumber: 1, pageSize: 10, cancellationToken);

// Respuesta incluye: Items, TotalCount, PageNumber, TotalPages, HasPreviousPage, HasNextPage
```

---

## ⚠️ COMMON EXCEPTIONS

### ValidationException - Excepción de Validación

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Exceptions/ValidationException.cs`

```csharp
namespace DConceptos_APK.Application.Common.Exceptions;

using FluentValidation.Results;

/// <summary>
/// Excepción lanzada cuando falla la validación de FluentValidation.
/// Utilizada por ValidationBehavior para capturar errores de validación.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Diccionario de errores agrupados por nombre de propiedad.
    /// </summary>
    /// <example>
    /// {
    ///     "Email": ["Email es requerido", "Formato de email inválido"],
    ///     "Password": ["Contraseña debe tener al menos 6 caracteres"]
    /// }
    /// </example>
    public IDictionary<string, string[]> Errors { get; }

    /// <summary>
    /// Constructor por defecto.
    /// </summary>
    public ValidationException()
        : base("Uno o más errores de validación ocurrieron.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Constructor que recibe los errores de FluentValidation.
    /// </summary>
    /// <param name="failures">Lista de errores de validación</param>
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

**📖 Cómo se usa:**

```csharp
// En ValidationBehavior, se lanza automáticamente
if (failures.Any())
{
    throw new ValidationException(failures);
}

// Luego se captura en ExceptionHandlingMiddleware y se formatea como:
// {
//   "statusCode": 400,
//   "message": "Errores de validación",
//   "errors": {
//     "Email": ["Email es requerido"],
//     "Password": ["Contraseña debe tener al menos 6 caracteres"]
//   }
// }
```

---

## 🔌 INTERFACES APPLICATION

### ICurrentUserService - Servicio de Usuario Actual

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/ICurrentUserService.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Abstracción para obtener información del usuario autenticado actual.
/// Implementado en Infrastructure usando HttpContext.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Obtiene el ID del usuario autenticado (desde JWT claims).
    /// </summary>
    /// <returns>ID del usuario o null si no está autenticado</returns>
    Guid? UserId { get; }

    /// <summary>
    /// Obtiene el email del usuario autenticado (desde JWT claims).
    /// </summary>
    /// <returns>Email del usuario o null si no está autenticado</returns>
    string? UserEmail { get; }

    /// <summary>
    /// Indica si el usuario actual está autenticado.
    /// </summary>
    bool IsAuthenticated { get; }
}
```

**📖 Ejemplo de uso:**

```csharp
// En un CommandHandler
public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result<Unit>>
{
    private readonly ICurrentUserService _currentUserService;

    public async Task<Result<Unit>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        // Obtener ID del usuario autenticado
        var currentUserId = _currentUserService.UserId;

        if (currentUserId == null)
            return Result<Unit>.Failure("Usuario no autenticado");

        // Usar currentUserId para validar permisos...
    }
}
```

---

### IDateTime - Servicio de Fecha y Hora

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/IDateTime.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Abstracción para obtener la fecha y hora actual.
/// Facilita testing al permitir mockear el tiempo.
/// </summary>
public interface IDateTime
{
    /// <summary>
    /// Obtiene la fecha y hora actual en UTC.
    /// </summary>
    DateTime UtcNow { get; }

    /// <summary>
    /// Obtiene la fecha y hora actual en la zona horaria local del servidor.
    /// </summary>
    DateTime Now { get; }
}
```

**📖 Ejemplo de uso:**

```csharp
// En un CommandHandler
public class RecordLoginCommandHandler : IRequestHandler<RecordLoginCommand, Result<Unit>>
{
    private readonly IDateTime _dateTime;

    public async Task<Result<Unit>> Handle(RecordLoginCommand request, CancellationToken cancellationToken)
    {
        // Usar fecha actual inyectada (testeable)
        user.RecordLastLogin(_dateTime.UtcNow);

        // En tests, puedes mockear:
        // _dateTimeMock.Setup(x => x.UtcNow).Returns(new DateTime(2024, 1, 15));
    }
}
```

---

### IJwtTokenGenerator - Generador de Tokens JWT

✅ **CÓDIGO PARA IMPLEMENTAR** (COMPLETO)  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/IJwtTokenGenerator.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

using DConceptos_APK.Domain.Entities;

/// <summary>
/// Abstracción para generación de tokens JWT.
/// Implementado en Infrastructure con configuración de JWT.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Genera un token JWT para el usuario especificado.
    /// </summary>
    /// <param name="user">Usuario para el cual generar el token</param>
    /// <returns>Token JWT como string (Bearer token)</returns>
    /// <remarks>
    /// El token incluye claims:
    /// - sub: UserId (Guid)
    /// - email: Email del usuario
    /// - role: Rol del usuario
    /// - jti: Identificador único del token
    /// </remarks>
    string GenerateToken(User user);

    /// <summary>
    /// Genera un refresh token aleatorio.
    /// </summary>
    /// <returns>Refresh token como string</returns>
    string GenerateRefreshToken();
}
```

**📖 Ejemplo de uso:**

```csharp
// En LoginCommandHandler
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthenticationResponse>>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public async Task<Result<AuthenticationResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Validar usuario...
        var user = await _repository.GetByEmailAsync(request.Email, cancellationToken);

        // Generar token JWT
        var token = _jwtTokenGenerator.GenerateToken(user);
        var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        return Result<AuthenticationResponse>.Success(new AuthenticationResponse
        {
            Token = token,
            RefreshToken = refreshToken,
            User = userDto
        });
    }
}
```

---

## 🏗️ SERVICIOS INFRASTRUCTURE (IMPLEMENTACIONES)

### CurrentUserService - Implementación

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Services/CurrentUserService.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using System.Security.Claims;
using DConceptos_APK.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Implementación de ICurrentUserService usando HttpContext para obtener usuario autenticado.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Obtiene el ID del usuario desde el claim "sub" del JWT.
    /// </summary>
    public Guid? UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    /// <summary>
    /// Obtiene el email del usuario desde el claim "email" del JWT.
    /// </summary>
    public string? UserEmail
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.Email);
        }
    }

    /// <summary>
    /// Verifica si el HttpContext tiene un usuario autenticado.
    /// </summary>
    public bool IsAuthenticated
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }
}
```

**📝 Notas importantes:**

- Requiere registrar `IHttpContextAccessor` en DI
- Claims estándar usados: `ClaimTypes.NameIdentifier` (UserId), `ClaimTypes.Email`
- Retorna `null` si no hay usuario autenticado

---

### DateTimeService - Implementación

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Services/DateTimeService.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Implementación de IDateTime usando DateTime.UtcNow del sistema.
/// </summary>
public class DateTimeService : IDateTime
{
    /// <summary>
    /// Obtiene la fecha y hora actual en UTC.
    /// </summary>
    public DateTime UtcNow => DateTime.UtcNow;

    /// <summary>
    /// Obtiene la fecha y hora actual en la zona horaria local.
    /// </summary>
    public DateTime Now => DateTime.Now;
}
```

**📝 Notas importantes:**

- Implementación simple pero crítica para testing
- Permite mockear tiempo en tests unitarios
- Siempre preferir `UtcNow` para persistencia

---

### JwtTokenGenerator - Implementación Completa

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/Authentication/JwtTokenGenerator.cs`

```csharp
namespace DConceptos_APK.Infrastructure.Authentication;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Generador de tokens JWT usando configuración de appsettings.json.
/// </summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;
    private readonly IDateTime _dateTime;

    public JwtTokenGenerator(IConfiguration configuration, IDateTime dateTime)
    {
        _configuration = configuration;
        _dateTime = dateTime;
    }

    /// <summary>
    /// Genera un token JWT para el usuario.
    /// </summary>
    public string GenerateToken(User user)
    {
        // Leer configuración JWT de appsettings
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey no configurada");
        var issuer = jwtSettings["Issuer"] ?? "DConceptos_APK";
        var audience = jwtSettings["Audience"] ?? "DConceptos_APK_Client";
        var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"] ?? "60");

        // Crear claims del usuario
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email.Value),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email.Value),
            new(ClaimTypes.Role, user.Rol.ToString()),
            new("nombre_completo", user.NombreCompleto)
        };

        // Crear clave de firma
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Crear token
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: _dateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Genera un refresh token aleatorio usando criptografía segura.
    /// </summary>
    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
```

**📝 Configuración requerida en `appsettings.json`:**

```json
{
  "JwtSettings": {
    "SecretKey": "TU_CLAVE_SUPER_SECRETA_MINIMO_32_CARACTERES_AQUI",
    "Issuer": "DConceptos_APK",
    "Audience": "DConceptos_APK_Client",
    "ExpiryMinutes": 60
  }
}
```

---

## ⚙️ CONFIGURACIÓN Y STARTUP

### DependencyInjection - Application Layer

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DependencyInjection.cs`

```csharp
namespace DConceptos_APK.Application;

using System.Reflection;
using DConceptos_APK.Application.Common.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Configuración de dependencias de Application Layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra servicios de Application (MediatR, Validators, Behaviors, AutoMapper).
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // Registrar Behaviors en orden: Logging → Validation → Performance
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            config.AddOpenBehavior(typeof(PerformanceBehavior<,>));
        });

        // Registrar todos los validadores de FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Registrar AutoMapper con todos los perfiles de mappings
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }
}
```

---

### DependencyInjection - Infrastructure Layer

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Infrastructure/DependencyInjection.cs`

```csharp
namespace DConceptos_APK.Infrastructure;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Infrastructure.Authentication;
using DConceptos_APK.Infrastructure.Persistence;
using DConceptos_APK.Infrastructure.Persistence.Repositories;
using DConceptos_APK.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Configuración de dependencias de Infrastructure Layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra servicios de Infrastructure (DbContext, Repositories, Services, Identity).
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar DbContext con PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
            )
        );

        // Registrar ASP.NET Core Identity
        services.AddIdentity<IdentityUser, IdentityRole>(options =>
        {
            // Configuración de contraseñas
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;

            // Configuración de bloqueo de cuenta
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // Configuración de usuario
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Registrar Repositories
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        // Registrar Services de Infrastructure
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTime, DateTimeService>();

        // Registrar HttpContextAccessor (requerido por CurrentUserService)
        services.AddHttpContextAccessor();

        return services;
    }
}
```

**📝 String de conexión en `appsettings.json`:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=DConceptos_DB;Username=postgres;Password=tu_password"
  }
}
```

---

### Program.cs - Configuración Completa

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Program.cs`

```csharp
using System.Text;
using DConceptos_APK.Application;
using DConceptos_APK.Infrastructure;
using DConceptos_APK.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// CONFIGURACIÓN DE SERVICIOS
// ========================================

// Agregar capas de Clean Architecture
builder.Services.AddApplication();  // MediatR, Validators, Behaviors, AutoMapper
builder.Services.AddInfrastructure(builder.Configuration);  // DbContext, Repositories, Services

// Configurar JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey no configurada");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero  // Eliminar margen de tolerancia de expiración
    };
});

builder.Services.AddAuthorization();

// Agregar Controllers
builder.Services.AddControllers();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "DConceptos API", Version = "v1" });

    // Configurar autenticación JWT en Swagger
    options.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingrese el token JWT en formato: Bearer {token}"
    });

    options.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ========================================
// CONFIGURACIÓN DEL PIPELINE
// ========================================

// Middleware de manejo de excepciones (PRIMERO)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS
app.UseCors("AllowAll");

// HTTPS Redirection
app.UseHttpsRedirection();

// Autenticación y Autorización (ORDEN CRÍTICO)
app.UseAuthentication();
app.UseAuthorization();

// Mapear controladores
app.MapControllers();

app.Run();
```

**📝 `appsettings.json` completo:**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=DConceptos_DB;Username=postgres;Password=tu_password"
  },
  "JwtSettings": {
    "SecretKey": "TU_CLAVE_SUPER_SECRETA_MINIMO_32_CARACTERES_COMPLETOS_AQUI",
    "Issuer": "DConceptos_APK",
    "Audience": "DConceptos_APK_Client",
    "ExpiryMinutes": 60
  }
}
```

---

## 🛡️ MIDDLEWARE

### ExceptionHandlingMiddleware - Manejo Global de Excepciones

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Middleware/ExceptionHandlingMiddleware.cs`

```csharp
namespace DConceptos_APK.WebApi.Middleware;

using System.Net;
using System.Text.Json;
using DConceptos_APK.Application.Common.Exceptions;
using DConceptos_APK.Domain.Exceptions;

/// <summary>
/// Middleware para capturar y formatear excepciones globalmente.
/// Convierte excepciones en respuestas HTTP estructuradas.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Excepción no manejada: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            // Excepciones de Application Layer
            ValidationException validationEx => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                message = "Errores de validación",
                errors = validationEx.Errors
            },

            // Excepciones de Domain Layer
            DomainException domainEx => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                message = domainEx.Message,
                errors = (object?)null
            },

            BusinessRuleViolationException businessEx => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                message = businessEx.Message,
                errors = (object?)null
            },

            InvalidEntityStateException invalidStateEx => new
            {
                statusCode = (int)HttpStatusCode.Conflict,
                message = invalidStateEx.Message,
                errors = (object?)null
            },

            InvalidValueException invalidValueEx => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                message = invalidValueEx.Message,
                errors = (object?)null
            },

            // Excepciones genéricas
            _ => new
            {
                statusCode = (int)HttpStatusCode.InternalServerError,
                message = "Ocurrió un error interno en el servidor",
                errors = (object?)null
            }
        };

        context.Response.StatusCode = response.statusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }
}
```

**📖 Ejemplo de respuestas:**

```json
// ValidationException (400)
{
  "statusCode": 400,
  "message": "Errores de validación",
  "errors": {
    "Email": ["Email es requerido"],
    "Password": ["Contraseña debe tener al menos 6 caracteres"]
  }
}

// BusinessRuleViolationException (400)
{
  "statusCode": 400,
  "message": "El usuario ya existe con este email",
  "errors": null
}

// Exception genérica (500)
{
  "statusCode": 500,
  "message": "Ocurrió un error interno en el servidor",
  "errors": null
}
```

**📝 Registro en `Program.cs`:**

```csharp
// DEBE SER EL PRIMER MIDDLEWARE
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

---

## �📋 DTOS COMPLETOS

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DTOs/UserDto.cs`

```csharp
namespace DConceptos_APK.Application.DTOs;

using DConceptos_APK.Domain.Enums;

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
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
```

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/DTOs/LoginResponseDto.cs`

```csharp
namespace DConceptos_APK.Application.DTOs;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// DTO de respuesta para login exitoso.
/// </summary>
public sealed record LoginResponseDto(
    string Token,
    Guid UserId,
    string Email,
    RolUser Role,
    DateTime ExpiresAt);
```

---

## 🗺️ AUTOMAPPER MAPPINGS COMPLETO

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Mappings/MappingProfile.cs`

```csharp
namespace DConceptos_APK.Application.Mappings;

using AutoMapper;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Entities;

/// <summary>
/// Perfil de mapeo de AutoMapper para entidades → DTOs.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User → UserDto
        CreateMap<User, UserDto>()
            .ForMember(
                dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value));
    }
}
```

---

## 🔐 JWT TOKEN GENERATOR

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.Application/Common/Interfaces/IJwtTokenGenerator.cs`

```csharp
namespace DConceptos_APK.Application.Common.Interfaces;

using DConceptos_APK.Domain.Entities;

/// <summary>
/// Interfaz para generar tokens JWT.
/// Definida en Application, implementada en Infrastructure.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Genera un token JWT para el usuario.
    /// </summary>
    string GenerateToken(User user);
}
```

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
/// Implementación del generador de tokens JWT.
/// </summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Value),
            new Claim(ClaimTypes.Role, user.Rol.ToString()),
            new Claim("nombre", user.NombreCompleto),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(
                int.Parse(_configuration["Jwt:ExpirationHours"]!)),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

**Configuración en appsettings.json:**

```json
{
  "Jwt": {
    "SecretKey": "TU_CLAVE_SECRETA_SUPER_SEGURA_DE_AL_MENOS_32_CARACTERES",
    "Issuer": "DConceptosAPI",
    "Audience": "DConceptosApp",
    "ExpirationHours": "24"
  }
}
```

---

## 🌐 CONTROLLERS COMPLETOS

### UsersController Completo

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Controllers/UsersController.cs`

```csharp
namespace DConceptos_APK.WebApi.Controllers;

using DConceptos_APK.Application.Features.Users.Commands.ActivateUser;
using DConceptos_APK.Application.Features.Users.Commands.ChangePassword;
using DConceptos_APK.Application.Features.Users.Commands.ChangeUserRole;
using DConceptos_APK.Application.Features.Users.Commands.CreateUser;
using DConceptos_APK.Application.Features.Users.Commands.DeactivateUser;
using DConceptos_APK.Application.Features.Users.Commands.UpdateUser;
using DConceptos_APK.Application.Features.Users.Queries.GetById;
using DConceptos_APK.Application.Features.Users.Queries.GetProfessionalsAvailable;
using DConceptos_APK.Application.Features.Users.Queries.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(
            nameof(GetUserById),
            new { id = result.Value },
            new { id = result.Value });
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var query = new GetByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtener usuarios con filtros y paginación
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] GetUsersQuery query)
    {
        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtener profesionales disponibles
    /// </summary>
    [HttpGet("professionals-available")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> GetProfessionalsAvailable()
    {
        var query = new GetProfessionalsAvailableQuery();
        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    /// <summary>
    /// Actualizar usuario
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(
        Guid id,
        [FromBody] UpdateUserCommand command)
    {
        if (id != command.UserId)
            return BadRequest(new { error = "El ID de la URL no coincide con el del body" });

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { id = result.Value });
    }

    /// <summary>
    /// Cambiar rol de usuario
    /// </summary>
    [HttpPatch("{id:guid}/change-role")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> ChangeUserRole(
        Guid id,
        [FromBody] ChangeUserRoleCommand command)
    {
        if (id != command.UserId)
            return BadRequest(new { error = "El ID no coincide" });

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { id = result.Value });
    }

    /// <summary>
    /// Desactivar usuario
    /// </summary>
    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> DeactivateUser(Guid id)
    {
        var command = new DeactivateUserCommand(id);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { id = result.Value });
    }

    /// <summary>
    /// Activar usuario
    /// </summary>
    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> ActivateUser(Guid id)
    {
        var command = new ActivateUserCommand(id);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { id = result.Value });
    }

    /// <summary>
    /// Cambiar contraseña
    /// </summary>
    [HttpPatch("{id:guid}/change-password")]
    public async Task<IActionResult> ChangePassword(
        Guid id,
        [FromBody] ChangePasswordCommand command)
    {
        if (id != command.UserId)
            return BadRequest(new { error = "El ID no coincide" });

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new { message = "Contraseña cambiada exitosamente" });
    }
}
```

---

### AuthController Completo

✅ **CÓDIGO PARA IMPLEMENTAR**  
**Ubicación:** `src/DConceptos_APK.WebApi/Controllers/AuthController.cs`

```csharp
namespace DConceptos_APK.WebApi.Controllers;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Features.Users.Commands.CreateUser;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IPasswordService _passwordService;

    public AuthController(
        IMediator mediator,
        IApplicationDbContext context,
        IJwtTokenGenerator tokenGenerator,
        IPasswordService passwordService)
    {
        _mediator = mediator;
        _context = context;
        _tokenGenerator = tokenGenerator;
        _passwordService = passwordService;
    }

    /// <summary>
    /// Registrar nuevo usuario
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return Ok(new
        {
            message = "Usuario registrado exitosamente",
            userId = result.Value
        });
    }

    /// <summary>
    /// Login de usuario
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // 1. Validar email
        var email = Email.Create(request.Email);

        // 2. Buscar usuario
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == email.Value);

        if (user == null)
            return Unauthorized(new { error = "Email o contraseña incorrectos" });

        // 3. Verificar contraseña
        var isPasswordValid = _passwordService.VerifyPassword(
            user.PasswordHash,
            request.Password);

        if (!isPasswordValid)
            return Unauthorized(new { error = "Email o contraseña incorrectos" });

        // 4. Verificar que esté activo
        if (!user.Activo)
            return Unauthorized(new { error = "Usuario desactivado" });

        // 5. Generar token
        var token = _tokenGenerator.GenerateToken(user);

        // 6. Registrar último acceso
        user.RecordLastLogin();
        await _context.SaveChangesAsync();

        // 7. Retornar respuesta
        var response = new LoginResponseDto(
            Token: token,
            UserId: user.Id,
            Email: user.Email.Value,
            Role: user.Rol,
            ExpiresAt: DateTime.UtcNow.AddHours(24));

        return Ok(response);
    }
}

/// <summary>
/// Request para login
/// </summary>
public record LoginRequest(string Email, string Password);
```

---

## 🎯 CASOS DE USO END-TO-END

### Caso de Uso 1: Crear Usuario

```
1. Cliente → POST /api/auth/register
   Body: { "completeName": "Juan Pérez", "email": "juan@example.com", ... }

2. AuthController recibe CreateUserCommand

3. MediatR Pipeline:
   - LoggingBehavior: Log inicio
   - ValidationBehavior: Valida con CreateUserCommandValidator
   - TransactionBehavior: Inicia transacción

4. CreateUserCommandHandler:
   - Verifica que email no exista
   - Hash password con IPasswordService
   - Crea User con User.Crear()
   - Guarda en DB
   - Publica UserRegistradoEvent

5. TransactionBehavior: Commit transacción

6. LoggingBehavior: Log fin

7. Respuesta: 200 OK { "userId": "guid" }
```

### Caso de Uso 2: Login

```
1. Cliente → POST /api/auth/login
   Body: { "email": "juan@example.com", "password": "..." }

2. AuthController.Login():
   - Busca user por email
   - Verifica password con IPasswordService
   - Verifica que esté activo
   - Genera JWT token con IJwtTokenGenerator
   - Registra último acceso
   - Retorna token

3. Respuesta: 200 OK { "token": "jwt...", "userId": "...", "role": "..." }
```

### Caso de Uso 3: Cambiar Rol de Usuario

```
1. Admin → PATCH /api/users/{id}/change-role
   Body: { "userId": "guid", "newRole": "ProfesionalTecnico" }

2. UsersController.ChangeUserRole()

3. MediatR Pipeline con ChangeUserRoleCommand

4. ChangeUserRoleCommandHandler:
   - Busca usuario
   - user.ChangeRole(newRole)
   - Publica UserRolCambiadoEvent
   - Guarda

5. Consumer de UserRolCambiadoEvent:
   - Envía email notificando cambio de rol

6. Respuesta: 200 OK
```

---

## ✅ RESUMEN DE IMPLEMENTACIÓN

### Archivos Creados/Actualizados en esta Parte 2:

**Commands (7):** ⭐ +2 NUEVOS

1. ✅ UpdateUser (Command + Validator + Handler)
2. ✅ ChangeUserRole (Command + Validator + Handler)
3. ✅ DeactivateUser (Command + Handler)
4. ✅ Activate User (Command + Handler)
5. ✅ ChangePassword (Command + Validator + Handler)
6. ✅ **Login** (Command + Validator + Handler) ⭐ NUEVO
7. ✅ **DeleteUser** (Command + Handler) ⭐ NUEVO

**Queries (4):** ⭐ +1 NUEVO

1. ✅ GetUsers (Query + Handler)
2. ✅ GetUserByEmail (Query + Handler)
3. ✅ GetProfessionalsAvailable (Query + Handler)
4. ✅**GetById** (Query + Validator + Handler) ⭐ NUEVO

**Behaviors (3):**

1. ✅ ValidationBehavior
2. ✅ LoggingBehavior
3. ✅ PerformanceBehavior

**Common Models (1):**

1. ✅ PaginatedList<T> (con método CreateAsync)

**Common Exceptions (1):**

1. ✅ ValidationException

**DTOs (2):**

1. ✅ UserDto
2. ✅ LoginResponseDto

**Interfaces Application (3):**

1. ✅ ICurrentUserService
2. ✅ IDateTime
3. ✅ IJwtTokenGenerator

**Servicios Infrastructure (4):**

1. ✅ CurrentUserService (implementación de ICurrentUserService)
2. ✅ DateTimeService (implementación de IDateTime)
3. ✅ JwtTokenGenerator (implementación de IJwtTokenGenerator)
4. ✅ PasswordService (implementación de IPasswordService)

**Configuración (3):**

1. ✅ DependencyInjection.cs (Application Layer)
2. ✅ DependencyInjection.cs (Infrastructure Layer)
3. ✅ Program.cs (configuración completa con JWT, CORS, Swagger, Middleware)

**Middleware (1):**

1. ✅ ExceptionHandlingMiddleware (manejo global de excepciones)

**Controllers (2):**

1. ✅ UsersController (7 endpoints: Create, GetById, GetUsers, GetProfessionals, Update, ChangeRole, Deactivate, Activate, ChangePassword)
2. ✅ AuthController (Register + Login)

---

### 📊 Estadísticas de la Parte 2:

- **Total de archivos:** ~40 archivos
- **Commands completos:** 7 (con validators y handlers)
- **Queries completas:** 4 (con handlers y validators donde aplique)
- **Endpoints API:** 9 endpoints RESTful
- **Behaviors:** 3 pipeline behaviors
- **Líneas de código:** ~3,500+ líneas

---

## 🎓 PRÓXIMOS PASOS

Ahora que tienes el módulo de **Usuario completo**, puedes:

1. ✅ Implementar las otras entidades (Solicitud, Proyecto, Obra, etc.)
2. ✅ Agregar tests unitarios para commands y queries
3. ✅ Implementar RefreshToken para renovación de tokens
4. ✅ Agregar rate limiting para protección API
5. ✅ Implementar health checks y monitoring
6. ✅ Agregar logging estructurado (Serilog)
7. ✅ Configurar Docker para deployment
8. ✅ Implementar cache con Redis (para consultas frecuentes)

---

**🎉 ¡Módulo de Usuario 100% Completado!**

✅ **PARTE 1:** Domain Layer, Entities, Value Objects, Events, Repositories  
✅ **PARTE 2:** Application Layer, Commands, Queries, Behaviors, Infrastructure, API

**📘 Ver [ENTIDAD_USUARIO_GUIA_COMPLETA.md](ENTIDAD_USUARIO_GUIA_COMPLETA.md) para Domain Layer e Infrastructure base.**

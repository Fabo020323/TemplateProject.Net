namespace DConceptos_APK.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using DConceptos_APK.Application.Features.Users.Commands.CreateUser;
using DConceptos_APK.Application.Features.Users.Queries.GetById;
using DConceptos_APK.WebApi.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using DConceptos_APK.Application.Features.Users.Commands.ChangePassword;
using DConceptos_APK.Application.Features.Users.Commands.DeleteUser;
using DConceptos_APK.Application.Features.Users.Commands.UpdateUserProfile;
using DConceptos_APK.Application.Features.Users.Queries.GetCurrentUserProfile;
using DConceptos_APK.Application.Features.Users.Queries.GetAllUsers;
using System.Security.Claims;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.WebApi.Contracts;
using DConceptos_APK.Application.Common.Models;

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
    /// Crea un nuevo usuario en el sistema (solo administradores).
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Creación Administrativa
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin crear nuevos usuarios con cualquier rol.
    /// A diferencia del registro público, este endpoint requiere autenticación
    /// y permisos administrativos.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Verificar autenticación y rol (SuperAdmin o Admin)
    /// 2. Validar que el email no exista previamente
    /// 3. Validar formato y requisitos de contraseña
    /// 4. Hashear contraseña con BCrypt
    /// 5. Crear entidad User con rol especificado
    /// 6. Marcar usuario como activo (IsActive = true)
    /// 7. Publicar evento UserCreatedEvent
    /// 8. Retornar UserDetailDto completo
    /// 9. Incluir Location header con URL del recurso creado
    /// ```
    /// 
    /// **DIFERENCIAS CON /api/auth/register:**
    /// - Requiere autenticación y rol administrativo
    /// - Puede asignar cualquier rol (incluyendo Admin)
    /// - No genera token JWT automáticamente
    /// - Retorna 201 Created con Location header
    /// 
    /// **VALIDACIONES:**
    /// - Usuario autenticado con rol SuperAdmin o Admin
    /// - Email único
    /// - Contraseña segura
    /// - Rol válido según enum RolUser
    /// </remarks>
    /// <param name="request">Datos del usuario a crear</param>
    /// <returns>Usuario creado con sus datos completos</returns>
    /// <response code="201">Usuario creado exitosamente. Retorna UserDetailDto y Location header.</response>
    /// <response code="400">Datos inválidos. Email duplicado o contraseña no cumple requisitos.</response>
    /// <response code="401">No autenticado. Token JWT requerido.</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Crear nuevo usuario (Admin)",
        Description = "Permite a administradores crear usuarios con cualquier rol. Requiere autenticación y permisos administrativos.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var command = new CreateUserCommand(
            request.NombreCompleto,
            request.Email,
            request.Password,
            request.Rol,
            request.Telefono,
            request.AvatarUrl
        );
        
        var result = await _mediator.Send(command);
        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error?.Message });
        }
        
        // result.Value ahora es UserDetailDto completo
        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    /// <summary>
    /// Obtiene los detalles completos de un usuario por su ID.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Consulta de Detalles
    /// 
    /// **USO:**
    /// Permite a administradores consultar la información completa de cualquier usuario
    /// registrado en el sistema mediante su identificador único.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Verificar autenticación y rol (SuperAdmin o Admin)
    /// 2. Buscar usuario en BD por ID (Guid)
    /// 3. SI usuario NO existe:
    ///    - Retornar 400 BadRequest con mensaje de error
    /// 4. SI usuario existe:
    ///    - Mapear entidad a UserDetailDto
    ///    - Retornar datos del usuario
    /// ```
    /// 
    /// **DATOS RETORNADOS:**
    /// - Id (Guid)
    /// - NombreCompleto
    /// - Email
    /// - Rol
    /// - Teléfono
    /// - Avatar URL
    /// - IsActive (estado del usuario)
    /// - Fechas de creación y actualización
    /// 
    /// **VALIDACIONES:**
    /// - Usuario autenticado con rol SuperAdmin o Admin
    /// - ID debe ser un Guid válido
    /// - Usuario debe existir en el sistema
    /// </remarks>
    /// <param name="id">ID único del usuario (Guid)</param>
    /// <param name="ct">Token de cancelación para cancelar la operación si es necesario</param>
    /// <returns>Datos completos del usuario</returns>
    /// <response code="200">Usuario encontrado. Retorna UserDetailDto.</response>
    /// <response code="400">Datos de validación inválidos.</response>
    /// <response code="404">Usuario no encontrado o ID inválido.</response>
    /// <response code="401">No autenticado. Token JWT requerido.</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpGet("{id}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Obtener usuario por ID",
        Description = "Consulta los detalles completos de un usuario específico mediante su ID. Solo accesible para administradores.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(UserDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var query = new GetByIdQuery(id);
        var result = await _mediator.Send(query, ct);
        
        if (result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "USER_NOT_FOUND" or "INVALID_USER_ID" => NotFound(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Cambia la contraseña de un usuario existente.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Cambio de Contraseña Autenticado
    /// 
    /// **USO:**
    /// Permite a un usuario cambiar su contraseña cuando conoce su contraseña actual.
    /// Este endpoint es diferente al flujo de recuperación (forgot-password/reset-password)
    /// ya que requiere la contraseña actual para mayor seguridad.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Buscar usuario por email
    /// 2. Validar que el usuario existe y está activo
    /// 3. Verificar contraseña actual con BCrypt.Verify
    /// 4. Validar que NewPassword == ConfirmNewPassword
    /// 5. Validar requisitos de contraseña segura
    /// 6. Validar que nueva contraseña sea diferente a la actual
    /// 7. Hashear nueva contraseña con BCrypt
    /// 8. Actualizar contraseña del usuario
    /// 9. Publicar evento UserChangePasswordEvent
    /// 10. Retornar confirmación de éxito
    /// ```
    /// 
    /// **DIFERENCIAS CON /api/auth/reset-password:**
    /// - Requiere conocer la contraseña actual
    /// - No usa tokens de reseteo
    /// - Usuario puede estar autenticado o no (AllowAnonymous)
    /// - Proceso más rápido (sin envío de emails)
    /// 
    /// **VALIDACIONES:**
    /// - Usuario existe y está activo
    /// - Contraseña actual es correcta
    /// - Nueva contraseña cumple requisitos de seguridad
    /// - Contraseñas nuevas coinciden
    /// - Nueva contraseña es diferente a la actual
    /// </remarks>
    /// <param name="request">Email, contraseña actual y nueva contraseña</param>
    /// <returns>Confirmación de cambio exitoso</returns>
    /// <response code="200">Contraseña cambiada exitosamente.</response>
    /// <response code="400">Contraseña actual incorrecta, nueva contraseña no cumple requisitos, o usuario no encontrado.</response>
    [HttpPatch("change-password")]
    [SwaggerOperation(
        Summary = "Cambiar contraseña (requiere contraseña actual)",
        Description = "Permite a un usuario cambiar su contraseña proporcionando la actual y la nueva. Diferente al flujo de recuperación por olvido.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var gmailUserClaim = User.FindFirst(ClaimTypes.Email)?.Value;
        if(gmailUserClaim == null || !gmailUserClaim.Equals(gmailUserClaim, StringComparison.Ordinal))
        {
            return Unauthorized(new { error = "El email proporcionado no coincide con el usuario autenticado" });
        }
        var command = new ChangePasswordCommand(
            Email: gmailUserClaim,
            CurrentPassword: request.CurrentPassword,
            NewPassword: request.NewPassword,
            ConfirmNewPassword: request.ConfirmNewPassword
        );

        var result = await _mediator.Send(command);
        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error?.Message });
        }
        
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtiene el perfil del usuario actualmente logueado.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Obtener Perfil Propio
    /// 
    /// **USO:**
    /// Permite a cualquier usuario autenticado consultar su propia información de perfil.
    /// El ID del usuario se extrae automáticamente del token JWT.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Extraer UserId del token JWT (ClaimTypes.NameIdentifier)
    /// 2. Buscar usuario en BD por ID
    /// 3. SI usuario NO existe → Retornar 404 NotFound
    /// 4. SI usuario está inactivo → Retornar error de usuario inactivo
    /// 5. Mapear entidad a UserDetailDto
    /// 6. Generar URL presignada del avatar si existe (válida por 7 días)
    /// 7. Retornar perfil completo con todos los datos
    /// ```
    /// 
    /// **DATOS RETORNADOS:**
    /// - Id (Guid)
    /// - NombreCompleto
    /// - Email
    /// - Rol (RolUser enum)
    /// - Teléfono (opcional)
    /// - AvatarUrl (URL presignada si existe avatar)
    /// - IsActive (estado del usuario)
    /// - FechaCreacion
    /// - FechaUltimoAcceso
    /// 
    /// **DIFERENCIAS CON /api/users/{id}:**
    /// - No requiere pasar ID en la URL (usa JWT)
    /// - Cualquier usuario autenticado puede acceder (no solo admins)
    /// - Solo puede ver su propio perfil
    /// 
    /// **VALIDACIONES:**
    /// - Token JWT válido y activo
    /// - Usuario debe existir en el sistema
    /// - Usuario debe estar activo (IsActive = true)
    /// </remarks>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Datos completos del perfil del usuario logueado</returns>
    /// <response code="200">Perfil obtenido exitosamente. Retorna UserDetailDto.</response>
    /// <response code="401">No autenticado. Token JWT requerido o inválido.</response>
    /// <response code="404">Usuario no encontrado en el sistema.</response>
    [HttpGet("profile")]
    [Authorize]
    [SwaggerOperation(
        Summary = "Obtener mi perfil",
        Description = "Consulta el perfil del usuario actualmente logueado. El ID se extrae del token JWT automáticamente.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(UserDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUserProfile(CancellationToken ct)
    {
        // Extraer ID del usuario autenticado desde el token JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { error = "No se pudo identificar al usuario autenticado" });
        }

        var query = new GetCurrentUserProfileQuery(userId);
        var result = await _mediator.Send(query, ct);

        if (result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "USER_NOT_FOUND" => NotFound(new { error = result.Error.Message }),
                "USER_INACTIVE" => BadRequest(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Actualiza el perfil del usuario autenticado.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** F005-BE - Actualización de perfil de usuario
    /// 
    /// **USO:**
    /// Permite al usuario modificar sus datos personales (nombre, teléfono, avatar).
    /// El usuario debe estar autenticado y solo puede modificar su propio perfil.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener ID del usuario desde el token JWT
    /// 2. Validar que se proporcione al menos un campo a actualizar
    /// 3. Validar formato de datos (nombre, teléfono)
    /// 4. SI se incluye avatar:
    ///    a. Validar tipo de imagen (jpeg, png, webp, gif)
    ///    b. Validar tamaño máximo (10MB)
    ///    c. Generar nombre único para el archivo
    ///    d. Subir a Minio (F141-BE) en carpeta "avatars"
    ///    e. Eliminar avatar anterior si existe
    /// 5. Actualizar campos modificados en la entidad User
    /// 6. Guardar cambios en base de datos
    /// 7. Retornar usuario actualizado con nuevos datos
    /// ```
    /// 
    /// **INTEGRACIÓN CON OTROS SERVICIOS:**
    /// - F141-BE: Subida de archivos a Minio (avatares)
    /// - Base de datos: Actualización de tabla usuarios
    /// 
    /// **VALIDACIONES:**
    /// - Usuario autenticado (token JWT válido)
    /// - Al menos un campo debe ser proporcionado
    /// - Nombre: 3-100 caracteres, solo letras y espacios
    /// - Teléfono: formato internacional (+573001234567)
    /// - Avatar: imagen válida, máximo 10MB
    /// </remarks>
    /// <param name="request">Datos a actualizar (todos opcionales pero al menos uno requerido)</param>
    /// <returns>Usuario actualizado con sus nuevos datos</returns>
    /// <response code="200">Perfil actualizado exitosamente. Retorna UpdateUserProfileDto.</response>
    /// <response code="400">Datos inválidos, usuario no encontrado, o error al subir avatar.</response>
    /// <response code="401">No autenticado. Token JWT requerido.</response>
    [HttpPatch("profile")]
    [Authorize]
    [SwaggerOperation(
        Summary = "Actualizar perfil de usuario",
        Description = "Permite al usuario autenticado modificar su nombre, teléfono y/o avatar. Incluye integración con Minio para gestión de avatares.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileRequest request)
    {
        // Obtener ID del usuario autenticado desde el token JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { error = "No se pudo identificar al usuario autenticado" });
        }

        // Preparar stream del avatar si se proporciona
        Stream? avatarStream = null;
        string? avatarFileName = null;
        string? avatarContentType = null;

        if (request.Avatar != null && request.Avatar.Length > 0)
        {
            avatarStream = request.Avatar.OpenReadStream();
            avatarFileName = request.Avatar.FileName;
            avatarContentType = request.Avatar.ContentType;
        }

        var command = new UpdateUserProfileCommand(
            UserId: userId,
            NombreCompleto: request.NombreCompleto,
            Telefono: request.Telefono,
            AvatarStream: avatarStream,
            AvatarFileName: avatarFileName,
            AvatarContentType: avatarContentType
        );

        var result = await _mediator.Send(command);

        // Limpiar stream si se creó
        if (avatarStream != null)
        {
            await avatarStream.DisposeAsync();
        }

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error?.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Elimina permanentemente un usuario del sistema.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Eliminación Permanente de Usuario (Hard Delete)
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin eliminar usuarios del sistema de forma permanente.
    /// El usuario SE ELIMINA FÍSICAMENTE de la base de datos. Esta acción es IRREVERSIBLE.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Verificar autenticación y rol (SuperAdmin o Admin)
    /// 2. Buscar usuario por ID
    /// 3. Validar que el usuario existe
    /// 4. Validar que NO es un SuperAdmin (no se pueden eliminar)
    /// 5. Eliminar usuario del repositorio (hard delete)
    /// 6. Guardar cambios en base de datos
    /// 7. Retornar confirmación con datos del usuario eliminado
    /// ```
    /// 
    /// **⚠️ IMPORTANTE - HARD DELETE:**
    /// - El usuario SE ELIMINA PERMANENTEMENTE de la base de datos
    /// - Esta acción NO es reversible
    /// - Los datos del usuario se pierden permanentemente
    /// - Proyectos y cotizaciones asociadas pueden quedar sin referencia
    /// - Para desactivar temporalmente, usar la funcionalidad de Activar/Desactivar
    /// 
    /// **REGLAS DE NEGOCIO:**
    /// - NO se pueden eliminar usuarios con rol SuperAdmin
    /// - Solo SuperAdmin y Admin tienen permisos
    /// - La eliminación es permanente e irreversible
    /// 
    /// **VALIDACIONES:**
    /// - Usuario autenticado con rol SuperAdmin o Admin
    /// - ID debe ser un Guid válido
    /// - Usuario debe existir
    /// - Usuario no debe ser SuperAdmin
    /// </remarks>
    /// <param name="id">ID único del usuario a eliminar (Guid)</param>
    /// <returns>Confirmación de eliminación con datos del usuario</returns>
    /// <response code="200">Usuario eliminado permanentemente. Retorna DeleteUserResponse.</response>
    /// <response code="400">Error de validación (es SuperAdmin).</response>
    /// <response code="404">Usuario no encontrado.</response>
    /// <response code="401">No autenticado. Token JWT requerido.</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Eliminar usuario permanentemente (Hard Delete)",
        Description = "Elimina permanentemente un usuario del sistema (eliminación física). IRREVERSIBLE. Solo accesible para SuperAdmin y Admin. NO elimina SuperAdmins.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var command = new DeleteUserCommand(id);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "USER_NOT_FOUND" => NotFound(new { error = result.Error.Message }),
                "CANNOT_DELETE_SUPERADMIN" => BadRequest(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(new 
        { 
            message = result.Value.Message,
            userId = result.Value.UserId,
            email = result.Value.Email
        });
    }

    /// <summary>
    /// Listar usuarios con filtros avanzados.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Usuarios - Listado con Filtros
    /// 
    /// **FILTROS DISPONIBLES:**
    /// 
    /// **1. Por Rol (Role):**
    /// - `SuperAdmin` - Superadministradores del sistema
    /// - `Admin` - Administradores
    /// - `ProfesionalTecnico` - Técnicos/Arquitectos
    /// - `Cliente` - Clientes
    /// - `null` - Todos los usuarios sin filtrar por rol
    /// 
    /// **2. Por Estado (IsActive):**
    /// - `true` - Solo usuarios activos
    /// - `false` - Solo usuarios inactivos
    /// - `null` - Todos los usuarios
    /// 
    /// **3. Por Búsqueda (SearchTerm):**
    /// - Busca en nombre completo y email
    /// - Ejemplo: "juan@example.com" o "Juan Pérez"
    /// 
    /// **4. Por Fecha de Creación:**
    /// - `CreatedFrom` - Desde fecha (formato: yyyy-MM-dd)
    /// - `CreatedTo` - Hasta fecha (formato: yyyy-MM-dd)
    /// 
    /// **5. Ordenamiento:**
    /// - `SortBy` - Campo para ordenar: NombreCompleto, Email, FechaCreacion
    /// - `SortDescending` - true (descendente) o false (ascendente)
    /// 
    /// **6. Paginación:**
    /// - `Page` - Número de página (inicia en 1)
    /// - `PageSize` - Elementos por página (máximo 100)
    /// 
    /// **EJEMPLOS DE USO:**
    /// 
    /// ```
    /// # Listar todos los clientes activos
    /// GET /api/users?Role=Cliente&amp;IsActive=true
    /// 
    /// # Listar todos los técnicos
    /// GET /api/users?Role=ProfesionalTecnico
    /// 
    /// # Listar todos los admins
    /// GET /api/users?Role=Admin
    /// 
    /// # Listar todos los usuarios sin filtro
    /// GET /api/users
    /// 
    /// # Buscar por nombre y ordenar
    /// GET /api/users?SearchTerm=Juan&amp;SortBy=NombreCompleto
    /// 
    /// # Usuarios creados en un rango de fechas
    /// GET /api/users?CreatedFrom=2026-01-01&amp;CreatedTo=2026-01-31
    /// ```
    /// 
    /// **RESPUESTA:**
    /// Retorna objeto paginado con:
    /// - `items`: Lista de usuarios
    /// - `pageNumber`: Página actual
    /// - `totalPages`: Total de páginas
    /// - `totalCount`: Total de registros
    /// - `hasPreviousPage`: Si hay página anterior
    /// - `hasNextPage`: Si hay página siguiente
    /// </remarks>
    /// <param name="query">Parámetros de filtrado y paginación</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista paginada de usuarios filtrados</returns>
    /// <response code="200">Lista de usuarios obtenida exitosamente</response>
    /// <response code="400">Parámetros de consulta inválidos (ej: rol no válido)</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Listar usuarios con filtros avanzados",
        Description = "Obtiene lista paginada de usuarios. Soporta filtros por rol (SuperAdmin, Admin, ProfesionalTecnico, Cliente), estado, búsqueda, fechas y ordenamiento.",
        Tags = new[] { "Gestión de Usuarios" }
    )]
    [ProducesResponseType(typeof(PaginatedList<UserListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllUsersQuery query,
        CancellationToken ct)
    {
        var result = await _mediator.Send(query, ct);
        
        if (result.IsFailure)
        {
            return BadRequest(new 
            { 
                error = result.Error?.Message ?? "Error al obtener usuarios",
                code = result.Error?.Code
            });
        }

        return Ok(result.Value);
    }
    
}
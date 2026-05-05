namespace DConceptos_APK.WebApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using DConceptos_APK.WebApi.Contracts.Projects;
using DConceptos_APK.Application.Features.Projects.Commands.AssignPhaseToProject;
using DConceptos_APK.Application.Features.Projects.Queries.GetByIdProject;
using DConceptos_APK.Application.Features.Projects.Queries.GetAllProjects;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.WebApi.Authorization;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.Features.Projects.Commands.UpdateProject;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Features.Projects.Commands.ArchiveProject;
using DConceptos_APK.Application.Features.Projects.Commands.DeleteProject;
using DConceptos_APK.Application.Features.Projects.Commands.ChangeProjectState;
using DConceptos_APK.Application.Features.Projects.Commands.TogglePhaseVisibility;
using DConceptos_APK.Application.Features.Projects.Commands.MarkAsCompletePhaseToProject;
using DConceptos_APK.Application.Features.Projects.Queries.GetTimeLineProject;

/// <summary>
/// Controlador para la gestión de proyectos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Asigna una fase a un proyecto existente.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Asignación de Fases
    /// 
    /// **USO:**
    /// Permite asignar una fase del proyecto (ej: Diseño, Construcción) a un proyecto específico.
    /// Las fases representan las etapas del proceso arquitectónico que el cliente ha contratado.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener proyecto por ID
    /// 2. Validar que el proyecto existe
    /// 3. Validar que la fase es válida y no duplicada
    /// 4. Validar reglas de negocio (ej: no se puede asignar ConstructionBudget)
    /// 5. Crear PhaseProjectEntity con estado inicial
    /// 6. Agregar fase al proyecto
    /// 7. Guardar cambios en base de datos
    /// 8. Retornar proyecto actualizado con todas sus fases
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Proyecto debe existir
    /// - Fase no puede estar duplicada (ni en fases ni en subfases)
    /// - No se puede asignar la fase ConstructionBudget directamente
    /// - Usuario autenticado
    /// 
    /// **FASES DISPONIBLES:**
    /// - **DesignProject:** Diseño del proyecto arquitectónico
    /// - **ConstructionProject:** Construcción del proyecto
    /// - **ManageProject:** Gestión y administración del proyecto
    /// - **ConstructionBudget:** Presupuesto de construcción (solo como subfase)
    /// - **LicensingProject:** Licenciamiento y permisos
    /// - **Appraisal:** Avalúo y tasación
    /// - **Supervision:** Supervisión de obra
    /// 
    /// **JERARQUÍA:**
    /// Las fases pueden tener subfases (máximo 2 niveles de profundidad).
    /// Use el endpoint de asignar subfase para agregar subfases a una fase existente.
    /// </remarks>
    /// <param name="projectId">ID del proyecto al que se asignará la fase</param>
    /// <param name="request">Datos de la fase a asignar</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Proyecto actualizado con la nueva fase asignada</returns>
    /// <response code="200">Fase asignada exitosamente</response>
    /// <response code="400">Datos inválidos o validación fallida (fase duplicada, reglas de negocio)</response>
    /// <response code="401">No autenticado</response>
    /// <response code="404">Proyecto no encontrado</response>
    [HttpPost("{projectId:guid}/assign-phase")]
    [Authorize( Roles = "Admin,SuperAdmin,Tecnico" )]
    [SwaggerOperation(
        Summary = "Asignar fase a proyecto",
        Description = "Asigna una fase del proyecto arquitectónico a un proyecto existente",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignPhaseToProject(
        [FromRoute] Guid projectId,
        [FromBody] AssignPhaseToProjectRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new AssignPhaseToProjectCommand(projectId, request.Phase);

        // 2. Ejecutar Command
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                data = result.Value,
                message = "Fase asignada exitosamente al proyecto"
            });
        }

        // 4. Manejar errores según el tipo
        if (result.Error?.Message.Contains("no encontrado") == true 
            || result.Error?.Message.Contains("no existe") == true)
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message
        });
    }

    [HttpGet("{projectId:guid}")]
    [SwaggerOperation(
        Summary = "Obtener proyecto por ID",
        Description = "Consulta los detalles completos de un proyecto específico mediante su ID.",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid projectId,
        CancellationToken cancellationToken
    )
    {
        var query = new GetByIdProjectQuery(projectId);
        var result = await _mediator.Send(query, cancellationToken);
        
        if (result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "PROJECT_NOT_FOUND" => NotFound(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(result.Value);
    }
    
    /// <summary>
    /// Obtiene una lista paginada de proyectos con filtros opcionales.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Listado con Filtros
    /// 
    /// **AUTORIZACIÓN DINÁMICA:**
    /// El acceso está controlado por el parámetro `role` de la query string:
    /// 
    /// - **Sin especificar `role` o `role=Admin`:**
    ///   → Solo Admin y SuperAdmin pueden ver todos los proyectos
    /// 
    /// - **`role=Cliente`:**
    ///   → Permitido para: Cliente, Admin, SuperAdmin
    ///   → Filtra proyectos relacionados con clientes
    /// 
    /// - **`role=Tecnico`:**
    ///   → Permitido para: Tecnico, Admin, SuperAdmin
    ///   → Filtra proyectos asignados a técnicos
    /// 
    /// **FILTROS DISPONIBLES:**
    /// - `page`: Número de página (default: 1)
    /// - `pageSize`: Elementos por página (default: 10, máx: 100)
    /// - `role`: Rol de filtrado (Cliente, Tecnico, Admin, SuperAdmin)
    /// - `clientId`: ID del cliente para filtrar sus proyectos (opcional)
    /// - `technicianId`: ID del técnico para filtrar proyectos asignados (opcional)
    /// - `searchTerm`: Búsqueda por ReferenceIdProject o Name
    /// - `estado`: Estado del proyecto (Activo, Pausado, Finalizado, Cancelado)
    /// - `isArchived`: true = solo archivados, false = solo activos, null = todos
    /// - `createdFrom`: Fecha de creación desde (formato: yyyy-MM-dd)
    /// - `createdTo`: Fecha de creación hasta (formato: yyyy-MM-dd)
    /// - `sortBy`: Campo de ordenamiento (CreatedAt, Name, Estado, UpdatedAt)
    /// - `sortDescending`: true = descendente, false = ascendente (default: true)
    /// 
    /// **EJEMPLOS DE USO:**
    /// ```
    /// GET /api/projects?page=1&amp;pageSize=20
    /// GET /api/projects?role=Cliente&amp;searchTerm=Casa
    /// GET /api/projects?clientId=uuid&amp;page=1
    /// GET /api/projects?technicianId=uuid&amp;estado=Activo
    /// GET /api/projects?estado=Activo&amp;isArchived=false
    /// GET /api/projects?createdFrom=2026-01-01&amp;createdTo=2026-12-31
    /// GET /api/projects?sortBy=Name&amp;sortDescending=false
    /// ```
    /// 
    /// **RESPUESTA:**
    /// Retorna objeto PaginatedList con:
    /// - `items`: Lista de proyectos (ProjectDto[])
    /// - `totalCount`: Total de registros
    /// - `currentPage`: Página actual
    /// - `totalPages`: Total de páginas
    /// </remarks>
    /// <param name="query">Parámetros de consulta con filtros y paginación</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista paginada de proyectos</returns>
    /// <response code="200">Proyectos obtenidos exitosamente</response>
    /// <response code="400">Parámetros de consulta inválidos</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado para el rol especificado</response>
    [HttpGet]
    [DynamicRoleAuthorization] // ← Autorización dinámica basada en 'role'
    [SwaggerOperation(
        Summary = "Listar proyectos con filtros",
        Description = "Obtiene una lista paginada de proyectos con filtros opcionales y autorización dinámica por rol.",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(PaginatedList<ProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllProjectsQuery query,
        CancellationToken ct)
    {
        var result = await _mediator.Send(query, ct);
        
        if (result.IsFailure)
        {
            return BadRequest(new 
            { 
                error = result.Error?.Message ?? "Error al obtener proyectos",
                code = result.Error?.Code
            });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Actualiza parcialmente un proyecto existente.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Actualización Parcial
    /// 
    /// **USO:**
    /// Permite actualizar uno o más campos de un proyecto existente.
    /// Solo los campos enviados en el request serán actualizados (partial update).
    /// Los campos omitidos o nulos conservarán sus valores actuales.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener proyecto por ID desde la base de datos
    /// 2. Validar que el proyecto existe
    /// 3. Por cada campo no nulo en el request:
    ///    a. Validar el nuevo valor (longitud, formato, etc.)
    ///    b. Actualizar el campo en la entidad
    /// 4. Guardar cambios en la base de datos
    /// 5. Retornar proyecto actualizado completo (ProjectDto)
    /// ```
    /// 
    /// **CAMPOS ACTUALIZABLES:**
    /// - `Name`: Nombre del proyecto (3-100 caracteres)
    /// - `Description`: Descripción detallada (máx 500 caracteres)
    /// - `CompleteUbication`: Ubicación completa (máx 200 caracteres)
    /// - `AreaMetersSquared`: Área en m² (debe ser mayor a 0)
    /// - `EstimatedEndDate`: Fecha estimada de finalización
    /// - `ActualEndDate`: Fecha real de finalización
    /// 
    /// **EJEMPLO - Actualizar solo nombre y descripción:**
    /// ```json
    /// PATCH /api/projects/{id}
    /// {
    ///   "name": "Casa Moderna Actualizada",
    ///   "description": "Proyecto residencial con nueva descripción"
    /// }
    /// ```
    /// 
    /// **EJEMPLO - Actualizar solo fechas:**
    /// ```json
    /// PATCH /api/projects/{id}
    /// {
    ///   "estimatedEndDate": "2026-12-31T00:00:00Z",
    ///   "actualEndDate": "2026-12-15T00:00:00Z"
    /// }
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Proyecto debe existir (404 si no existe)
    /// - Campos enviados deben cumplir reglas de validación
    /// - Al menos un campo debe ser enviado
    /// - Usuario autenticado requerido
    /// 
    /// **AUTORIZACIÓN:**
    /// Todos los usuarios autenticados pueden actualizar proyectos.
    /// (Considera agregar [Authorize(Roles = "Admin,SuperAdmin,Tecnico")] si es necesario)
    /// </remarks>
    /// <param name="projectId">ID único del proyecto a actualizar (GUID)</param>
    /// <param name="request">Campos a actualizar (todos opcionales)</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Proyecto actualizado con todos sus campos</returns>
    /// <response code="200">Proyecto actualizado exitosamente. Retorna ProjectDto completo.</response>
    /// <response code="400">Datos inválidos o error de validación.</response>
    /// <response code="401">No autenticado. Token JWT requerido.</response>
    /// <response code="404">Proyecto no encontrado.</response>
    [HttpPatch("{projectId:guid}")]
    [SwaggerOperation(
        Summary = "Actualizar proyecto",
        Description = "Actualiza parcialmente uno o más campos de un proyecto existente. Solo los campos enviados serán modificados.",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject(
        [FromRoute] Guid projectId,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProjectCommand(
            projectId,
            request?.Name,
            request?.Description,
            request?.CompleteUbication,
            request?.AreaMetersSquared,
            request?.EstimatedEndDate,
            request?.ActualEndDate
        );

        var result = await _mediator.Send(command, cancellationToken);

        if(result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "PROJECT_NOT_FOUND" => NotFound(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(result.Value);
    }

    [HttpPatch("{projectId:guid}/archived-status")]
    [SwaggerOperation(
        Summary = "Archivar/desarchivar ",
        Description = "Archivar desarchivar un proyectos",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> ArchiveOrDesarchiveProject(
        [FromRoute] Guid projectId,
        [FromBody] ArchiveOrDesarchiveProjectRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ArchiveProjectCommand(projectId, request.IsArchived, request.Reason);
        var result = await _mediator.Send(command, cancellationToken);

        if(result.IsFailure)
        {
            return result.Error?.Code switch
            {
                "PROJECT_NOT_FOUND" => NotFound(new { error = result.Error.Message }),
                _ => BadRequest(new { error = result.Error?.Message ?? "Error desconocido" })
            };
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Elimina un proyecto.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Eliminación con Validaciones
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin eliminar un proyecto con validaciones específicas.
    /// 
    /// **VALIDACIONES:**
    /// Solo se puede eliminar un proyecto si NO está en estado Completado.
    /// 
    /// **REGLA DE NEGOCIO:**
    /// - ✅ **Permitido**: Proyectos en estado Activo, Cancelado o cualquier otro estado
    /// - ✅ **Permitido**: Proyectos archivados (IsArchived = true)
    /// - ❌ **NO permitido**: Proyectos en estado Completado
    /// 
    /// **RAZÓN:**
    /// Los proyectos completados deben preservarse por razones de:
    /// - Auditoría de trabajos realizados
    /// - Historial de clientes y técnicos
    /// - Referencias para futuros proyectos similares
    /// - Cumplimiento de normativas y contratos
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el ID sea un GUID válido (FluentValidation)
    /// 2. Buscar el proyecto por ID
    /// 3. Validar estado usando ValidateDeletion() del Domain:
    ///    - Si estado = Completado → Rechazar eliminación
    ///    - Si estado = Activo/Cancelado/Otro → Permitir eliminación
    /// 4. Ejecutar eliminación (hard delete)
    ///    - EF Core eliminará en cascada las fases asociadas (PhaseProjectEntity)
    /// 5. Guardar cambios en base de datos
    /// 6. Retornar confirmación con número de referencia
    /// ```
    /// 
    /// **RESPUESTAS:**
    /// - 200 OK: Proyecto eliminado exitosamente
    /// - 400 Bad Request: No se puede eliminar (estado Completado o validación fallida)
    /// - 404 Not Found: Proyecto no encontrado
    /// - 401 Unauthorized: No autenticado
    /// - 403 Forbidden: No tiene permisos (requiere Admin o SuperAdmin)
    /// 
    /// **EJEMPLO DE USO:**
    /// ```
    /// DELETE /api/projects/3fa85f64-5717-4562-b3fc-2c963f66afa6
    /// ```
    /// </remarks>
    /// <param name="projectId">ID del proyecto a eliminar</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="200">Proyecto eliminado exitosamente</response>
    /// <response code="400">No se puede eliminar (estado Completado o validación fallida)</response>
    /// <response code="404">Proyecto no encontrado</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpDelete("{projectId:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Eliminar proyecto",
        Description = "Elimina un proyecto con validaciones específicas. No se pueden eliminar proyectos completados.",
        Tags = new[] { "Projects" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProject(
        [FromRoute] Guid projectId,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new DeleteProjectCommand(projectId);

        // 2. Ejecutar Command a través de MediatR
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                message = result.Value.Message
            });
        }

        // Manejar diferentes tipos de errores basados en el código
        if (result.Error?.Code == "PROJECT_NOT_FOUND")
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message,
                code = result.Error.Code
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }

    /// <summary>
    /// Cambia el estado de un proyecto.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Cambio de Estado con Validaciones
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin cambiar el estado de un proyecto aplicando reglas estrictas.
    /// 
    /// **REGLAS DE NEGOCIO:**
    /// 
    /// **1. CAMBIOS INCREMENTALES:**
    /// - ✅ Activo (1) → Completado (2): Permitido
    /// - ❌ Completado (2) → Activo (1): NO permitido (retroceso)
    /// - ❌ Saltos de estado: NO permitidos (debe ser consecutivo)
    /// 
    /// **2. ESTADO CANCELADO:**
    /// - Si se cambia a Cancelado (3), el proyecto se ELIMINA del sistema
    /// - Razón: Proyectos cancelados no deben continuar en el sistema
    /// - Diferencia con archivado: Archivado = pausa temporal, Cancelado = eliminación definitiva
    /// 
    /// **3. ESTADO COMPLETADO:**
    /// - Solo se permite si TODAS las fases (principales y subfases) están Completadas
    /// - Validación automática de fases antes de permitir el cambio
    /// - Registra automáticamente la fecha real de finalización (ActualEndDate)
    /// 
    /// **4. PROYECTOS ARCHIVADOS:**
    /// - NO se puede cambiar estado si el proyecto está archivado
    /// - Primero debe desarchivarse, luego cambiar estado
    /// 
    /// **5. MISMO ESTADO:**
    /// - NO se permite cambiar al estado actual
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el projectId sea válido (FluentValidation)
    /// 2. Validar que el newState sea un enum válido (FluentValidation)
    /// 3. Buscar el proyecto por ID
    /// 4. Validar cambio de estado usando ValidateStateChange() del Domain:
    ///    - Verificar que no esté archivado
    ///    - Verificar que no sea el mismo estado
    ///    - Si es Cancelado → Indicar que requiere eliminación
    ///    - Verificar que sea incremental (no retroceder)
    ///    - Verificar que no salte estados
    ///    - Si es Completado → Verificar que todas las fases estén completadas
    /// 5. Si RequiresDeletion = true:
    ///    - Eliminar proyecto (hard delete)
    ///    - Retornar mensaje de cancelación y eliminación
    /// 6. Si no requiere eliminación:
    ///    - Ejecutar cambio de estado
    ///    - Si es Completado → Registrar ActualEndDate
    /// 7. Guardar cambios en base de datos
    /// 8. Retornar confirmación con el nuevo estado
    /// ```
    /// 
    /// **RESPUESTAS:**
    /// - 200 OK: Estado cambiado exitosamente (o proyecto cancelado y eliminado)
    /// - 400 Bad Request: Validación fallida (retroceso, fases incompletas, archivado, etc.)
    /// - 404 Not Found: Proyecto no encontrado
    /// - 401 Unauthorized: No autenticado
    /// - 403 Forbidden: No tiene permisos (requiere Admin o SuperAdmin)
    /// 
    /// **EJEMPLOS DE USO:**
    /// ```json
    /// // Completar proyecto
    /// PATCH /api/projects/{id}/state
    /// { "newState": 2 }
    /// 
    /// // Cancelar proyecto (será eliminado)
    /// PATCH /api/projects/{id}/state
    /// { "newState": 3 }
    /// ```
    /// </remarks>
    /// <param name="projectId">ID del proyecto</param>
    /// <param name="request">Nuevo estado del proyecto</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Confirmación de cambio de estado o eliminación</returns>
    /// <response code="200">Estado cambiado exitosamente (o proyecto cancelado y eliminado)</response>
    /// <response code="400">Validación fallida (retroceso, fases incompletas, archivado, mismo estado, etc.)</response>
    /// <response code="404">Proyecto no encontrado</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpPatch("{projectId:guid}/state")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Cambiar estado del proyecto",
        Description = "Cambia el estado de un proyecto con validaciones estrictas. Estado Cancelado elimina el proyecto.",
        Tags = new[] { "Projects" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ChangeProjectState(
        [FromRoute] Guid projectId,
        [FromBody] ChangeProjectStateRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new ChangeProjectStateCommand(projectId, request.NewState);

        // 2. Ejecutar Command a través de MediatR
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                message = result.Value.Message
            });
        }

        // Manejar diferentes tipos de errores basados en el código
        if (result.Error?.Code == "PROJECT_NOT_FOUND")
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message,
                code = result.Error.Code
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }

    /// <summary>
    /// Cambia la visibilidad de una fase para el cliente.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Visibilidad de Fases
    /// 
    /// **USO:**
    /// Permite ocultar o mostrar una fase específica del proyecto al cliente.
    /// Útil cuando se quiere mantener información interna que el cliente no debe ver.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener proyecto por ID
    /// 2. Buscar fase específica (puede ser principal o subfase)
    /// 3. Validar que no sea el mismo estado de visibilidad
    /// 4. Cambiar visibilidad
    /// 5. Guardar cambios
    /// 6. Retornar confirmación
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Proyecto debe existir
    /// - Fase debe existir en el proyecto
    /// - No puede cambiar a un estado que ya tiene
    /// - Solo Admin y SuperAdmin pueden ejecutar esta acción
    /// 
    /// **CASOS DE USO:**
    /// - Ocultar fases en progreso al cliente hasta que estén listas
    /// - Ocultar detalles técnicos o presupuestarios internos
    /// - Mostrar fases cuando estén listas para revisión del cliente
    /// </remarks>
    /// <param name="projectId">ID del proyecto</param>
    /// <param name="phaseId">ID de la fase a modificar</param>
    /// <param name="request">Estado de visibilidad deseado</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Confirmación del cambio de visibilidad</returns>
    /// <response code="200">Visibilidad cambiada exitosamente</response>
    /// <response code="400">Validación fallida o estado duplicado</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado (requiere Admin o SuperAdmin)</response>
    /// <response code="404">Proyecto o fase no encontrado</response>
    [HttpPatch("{projectId:guid}/phases/{phaseId:guid}/visibility")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [SwaggerOperation(
        Summary = "Cambiar visibilidad de fase",
        Description = "Cambia la visibilidad de una fase específica para el cliente",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TogglePhaseVisibility(
        [FromRoute] Guid projectId,
        [FromRoute] Guid phaseId,
        [FromBody] TogglePhaseVisibilityRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new TogglePhaseVisibilityCommand(projectId, phaseId, request.IsVisible);

        // 2. Ejecutar Command a través de MediatR
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                message = result.Value.Message
            });
        }

        // Manejar diferentes tipos de errores
        if (result.Error?.Code == "PROJECT_NOT_FOUND" || result.Error?.Code == "PHASE_NOT_FOUND")
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message,
                code = result.Error.Code
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }

    /// <summary>
    /// Marcar fase como completa en un proyecto.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Marcar Fase como Completa
    /// 
    /// **USO:**
    /// Permite marcar una fase específica del proyecto como completa.
    /// Funciona tanto para fases principales como para subfases.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener proyecto por ID
    /// 2. Buscar fase específica (puede ser principal o subfase)
    /// 3. Validar usando lógica del Domain (SetCompletePhase)
    /// 4. Marcar fase como completa
    /// 5. Guardar cambios
    /// 6. Retornar confirmación
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Proyecto debe existir
    /// - Fase debe existir en el proyecto
    /// - Fase no debe estar ya completada
    /// - Fase no puede estar en estado Pendiente (debe estar en EnProceso)
    /// - Si es fase principal: todas sus subfases deben estar completadas
    /// - Si es subfase: las subfases anteriores deben estar completadas
    /// - Solo Admin, SuperAdmin y Técnico pueden ejecutar esta acción
    /// 
    /// **CASOS DE USO:**
    /// - Marcar fase como completa cuando el trabajo está terminado
    /// - Avanzar en el progreso del proyecto
    /// - Permitir cambio de estado del proyecto si todas las fases están completas
    /// </remarks>
    /// <param name="projectId">ID del proyecto</param>
    /// <param name="phaseId">ID de la fase a marcar como completa</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Confirmación del cambio</returns>
    /// <response code="200">Fase marcada como completa exitosamente</response>
    /// <response code="400">Validación fallida (fase pendiente, subfases incompletas, etc.)</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado (requiere Admin, SuperAdmin o Técnico)</response>
    /// <response code="404">Proyecto o fase no encontrado</response>
    [HttpPatch("{projectId:guid}/phases/{phaseId:guid}/complete")]
    [Authorize(Roles = "Admin,SuperAdmin,ProfesionalTecnico")]
    [SwaggerOperation(
        Summary = "Marcar fase como completa",
        Description = "Marca una fase específica del proyecto como completa con validaciones de negocio",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkPhaseAsComplete(
        [FromRoute] Guid projectId,
        [FromRoute] Guid phaseId,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new MarkAsCompletePhaseToProjectCommand(projectId, phaseId);

        // 2. Ejecutar Command a través de MediatR
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                message = result.Value.Message
            });
        }

        // Manejar diferentes tipos de errores
        if (result.Error?.Code == "PROJECT_NOT_FOUND" || result.Error?.Code == "PHASE_NOT_FOUND")
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message,
                code = result.Error.Code
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }

    /// <summary>
    /// Obtener línea de tiempo del proyecto (timeline de fases).
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Proyectos - Línea de Tiempo
    /// 
    /// **USO:**
    /// Obtiene la línea de tiempo completa del proyecto mostrando todas las fases y subfases
    /// con sus fechas de inicio y fin, en el orden en que fueron agregadas.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener proyecto por ID
    /// 2. Validar que el proyecto existe
    /// 3. Obtener lista de fases principales y subfases con sus fechas
    /// 4. Mapear nombres de fases usando EnumMember (ej: "Fase_Levantamiento")
    /// 5. Retornar lista ordenada de fases con fechas
    /// ```
    /// 
    /// **CARACTERÍSTICAS:**
    /// - Incluye fases principales y subfases en orden secuencial
    /// - Usa nombres legibles de fases (valores EnumMember, no nombres de código)
    /// - Las fechas pueden ser null si la fase no ha iniciado/completado
    /// - Útil para mostrar progreso del proyecto en timeline UI
    /// 
    /// **CASOS DE USO:**
    /// - Mostrar timeline visual del proyecto al cliente
    /// - Seguimiento de progreso de fases
    /// - Planificación y estimación de fechas
    /// - Reportes de estado del proyecto
    /// </remarks>
    /// <param name="projectId">ID del proyecto</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de fases con sus fechas</returns>
    /// <response code="200">Timeline obtenido exitosamente</response>
    /// <response code="404">Proyecto no encontrado o sin fases</response>
    /// <response code="400">Error en la solicitud</response>
    /// <response code="401">No autenticado</response>
    [HttpGet("{projectId:guid}/timeline")]
    [Authorize]
    [SwaggerOperation(
        Summary = "Obtener línea de tiempo del proyecto",
        Description = "Obtiene todas las fases y subfases del proyecto con sus fechas de inicio y fin",
        Tags = new[] { "Projects" })]
    [ProducesResponseType(typeof(List<TimeLinePhasesProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectTimeline(
        [FromRoute] Guid projectId,
        CancellationToken cancellationToken)
    {
        // 1. Crear Query
        var query = new GetTimeLineProjectQuery(projectId);

        // 2. Ejecutar Query a través de MediatR
        var result = await _mediator.Send(query, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                data = result.Value
            });
        }

        // Manejar diferentes tipos de errores
        if (result.Error?.Code == "PROJECT_NOT_FOUND" || result.Error?.Code == "PHASES_NOT_FOUND")
        {
            return NotFound(new
            {
                success = false,
                error = result.Error.Message,
                code = result.Error.Code
            });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }
    }

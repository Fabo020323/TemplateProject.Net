namespace DConceptos_APK.WebApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using DConceptos_APK.WebApi.Contracts.RequestQuotes;
using DConceptos_APK.Application.Features.RequestQuotes.Commands.CreateRequestQuote;
using DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateStateForRequestQuote;
using DConceptos_APK.Application.Features.RequestQuotes.Commands.AssignTechnicianToRequestQuote;
using DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByClient;
using DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByTechnician;
using DConceptos_APK.Application.Features.RequestQuotes.Queries.GetAllRequestQuotes;
using DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateRequestQuote;
using DConceptos_APK.Application.Features.RequestQuotes.Commands.DeleteRequestQuote;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestQuotesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserRepository _userRepository;

    public RequestQuotesController(
        IMediator mediator,
        IUserRepository userRepository)
    {
        _mediator = mediator;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Crea una nueva solicitud de cotización.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Cotizaciones - Creación por Cliente
    /// 
    /// **USO:**
    /// Permite a un cliente autenticado solicitar una cotización para un proyecto arquitectónico.
    /// El sistema calcula automáticamente un precio aproximado basado en los parámetros proporcionados.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Obtener usuario autenticado (Cliente)
    /// 2. Validar datos del request (Topic-Space, Topic-Local, especialidades, fases)
    /// 3. Calcular precio aproximado usando PricingService
    ///    - Precio = (Espacio × Especialidades × Fases × Estilo) + Ubicación
    /// 4. Crear entidad RequestQuote con estado "Pendiente"
    /// 5. Generar número de referencia único (DC-YYYY-XXXXXXXX)
    /// 6. Publicar evento RequestQuoteCreatedEvent
    /// 7. Enviar notificación por email al cliente y técnicos
    /// 8. Retornar solicitud creada con precio calculado
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Usuario autenticado
    /// - Space debe corresponder al Topic seleccionado
    /// - Local debe corresponder al Topic seleccionado
    /// - Al menos 1 especialidad seleccionada
    /// - Al menos 1 fase del proyecto seleccionada
    /// - Imagen de referencia máximo 500 caracteres (opcional)
    /// 
    /// **CÁLCULO DE PRECIO:**
    /// El precio se obtiene desde la tabla PriceConfiguration en base de datos.
    /// Los valores se actualizan sin necesidad de desplegar código.
    /// 
    /// **ESTADOS:**
    /// - **Pendiente:** Estado inicial tras la creación
    /// - **EnRevision:** Asignado a un técnico para revisión
    /// - **Aprobada:** Aprobada por el técnico, se crea proyecto automáticamente
    /// - **Rechazada:** Rechazada con razón especificada
    /// </remarks>
    /// <param name="request">Datos de la solicitud de cotización</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Solicitud de cotización creada con precio calculado</returns>
    /// <response code="201">Solicitud creada exitosamente</response>
    /// <response code="400">Datos inválidos o validación fallida</response>
    /// <response code="401">No autenticado</response>
    [HttpPost]
    [Authorize(Roles = "Cliente,SuperAdmin")]
    [SwaggerOperation(
        Summary = "Crear solicitud de cotización",
        Description = "Crea una nueva solicitud de cotización con cálculo automático de precio",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateRequestQuote(
        [FromBody] CreateRequestQuoteRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Obtener ID del usuario autenticado
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Usuario no autenticado o token inválido" });
        }

        // 2. Obtener entidad User desde el repositorio
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
        {
            return Unauthorized(new { message = "Usuario no encontrado" });
        }

        // 3. Crear Command (el technical será null por ahora, se asigna después)
        var command = new CreateRequestQuoteCommand(
            request.Topic,
            request.Place,
            request.Local,
            request.Space,
            request.Ubication,
            request.SpecialityToBeHireds,
            user,           // Client
            null!,          // Technical (se asigna después por un admin)
            request.ProjectPhases,
            request.ArchitecturalStyle,
            request.ReferenceImage);

        // 4. Ejecutar Command
        var result = await _mediator.Send(command, cancellationToken);

        // 5. Retornar respuesta
        if (result.IsSuccess)
        {
            return Created(
                $"/api/requestquotes/{result.Value.ReferenceNumber}",
                new
                {
                    success = true,
                    data = result.Value,
                    message = "Solicitud de cotización creada exitosamente"
                });
        }

        return BadRequest(new
        {
            success = false,
            error = result.Error?.Message
        });
    }

    /// <summary>
    /// Obtiene todas las solicitudes de cotización de un cliente específico.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Consulta de Solicitudes por Cliente
    /// 
    /// **USO:**
    /// Permite obtener el historial completo de solicitudes de cotización de un cliente.
    /// Útil para:
    /// - Cliente consulta sus propias solicitudes
    /// - Administrador visualiza solicitudes de un cliente específico
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el clientId sea un GUID válido (FluentValidation)
    /// 2. Verificar que el cliente existe en la base de datos
    /// 3. Obtener todas las solicitudes del cliente desde el repositorio
    ///    - Incluye información del Cliente y Técnico (Eager Loading)
    ///    - Ordenadas por fecha de creación (más recientes primero)
    /// 4. Mapear entidades a DTOs usando AutoMapper
    /// 5. Retornar lista de solicitudes
    /// ```
    /// 
    /// **INFORMACIÓN RETORNADA:**
    /// - Datos completos de cada solicitud
    /// - Información del cliente y técnico asignado
    /// - Estado actual de cada solicitud
    /// - Fechas de creación, aprobación y rechazo
    /// - Precio calculado
    /// 
    /// **ORDENAMIENTO:**
    /// Las solicitudes se retornan ordenadas por fecha de creación descendente
    /// (más recientes primero).
    /// 
    /// **PATRÓN UTILIZADO:**
    /// - **CQRS Query**: Operación de solo lectura
    /// - **Repository Pattern**: Abstracción de acceso a datos
    /// - **DTO Pattern**: Separación entre entidad de dominio y respuesta
    /// </remarks>
    /// <param name="clientId">ID del cliente</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Lista de solicitudes de cotización del cliente</returns>
    /// <response code="200">Lista de solicitudes obtenida exitosamente</response>
    /// <response code="404">Cliente no encontrado</response>
    /// <response code="400">ClientId inválido</response>
    /// <response code="401">No autenticado</response>
    [HttpGet("client/{clientId:guid}")]
    [Authorize(Roles = "Admin,SuperAdmin,Cliente")]
    [SwaggerOperation(
        Summary = "Obtener solicitudes por cliente",
        Description = "Retorna todas las solicitudes de cotización de un cliente específico",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetRequestQuotesByClient(
        [FromRoute] Guid clientId,
        CancellationToken cancellationToken)
    {
        // 1. Crear Query
        var query = new GetRequestQuotesByClientQuery(clientId);

        // 2. Ejecutar Query a través de MediatR
        var result = await _mediator.Send(query, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                data = result.Value,
                count = result.Value.Count,
                message = $"Se encontraron {result.Value.Count} solicitud(es) para el cliente"
            });
        }

        // Manejar diferentes tipos de errores basados en el código
        if (result.Error?.Code == "CLIENT_NOT_FOUND")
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

    /// <summary>
    /// Obtiene todas las solicitudes de cotización asignadas a un técnico específico.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Consulta de Solicitudes por Técnico
    /// 
    /// **USO:**
    /// Permite obtener todas las solicitudes asignadas a un técnico.
    /// Útil para:
    /// - Técnico consulta su carga de trabajo
    /// - Administrador visualiza asignaciones de un técnico
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el technicianId sea un GUID válido (FluentValidation)
    /// 2. Verificar que el técnico existe en la base de datos
    /// 3. Obtener todas las solicitudes asignadas al técnico desde el repositorio
    ///    - Solo solicitudes con técnico asignado (Technical != null)
    ///    - Incluye información del Cliente y Técnico (Eager Loading)
    ///    - Ordenadas por fecha de creación (más recientes primero)
    /// 4. Mapear entidades a DTOs usando AutoMapper
    /// 5. Retornar lista de solicitudes
    /// ```
    /// 
    /// **INFORMACIÓN RETORNADA:**
    /// - Datos completos de cada solicitud asignada
    /// - Información del cliente y técnico
    /// - Estado actual de cada solicitud
    /// - Fechas relevantes (creación, aprobación, rechazo)
    /// 
    /// **ORDENAMIENTO:**
    /// Las solicitudes se retornan ordenadas por fecha de creación descendente
    /// (más recientes primero).
    /// </remarks>
    /// <param name="technicianId">ID del técnico</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Lista de solicitudes asignadas al técnico</returns>
    /// <response code="200">Lista de solicitudes obtenida exitosamente</response>
    /// <response code="404">Técnico no encontrado</response>
    /// <response code="400">TechnicianId inválido</response>
    /// <response code="401">No autenticado</response>
    [HttpGet("technician/{technicianId:guid}")]
    [Authorize(Roles = "Admin,SuperAdmin,ProfesionalTecnico")]
    [SwaggerOperation(
        Summary = "Obtener solicitudes por técnico",
        Description = "Retorna todas las solicitudes de cotización asignadas a un técnico específico",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetRequestQuotesByTechnician(
        [FromRoute] Guid technicianId,
        CancellationToken cancellationToken)
    {
        // 1. Crear Query
        var query = new GetRequestQuotesByTechnicianQuery(technicianId);

        // 2. Ejecutar Query a través de MediatR
        var result = await _mediator.Send(query, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                data = result.Value,
                count = result.Value.Count,
                message = $"Se encontraron {result.Value.Count} solicitud(es) asignadas al técnico"
            });
        }

        // Manejar diferentes tipos de errores basados en el código
        if (result.Error?.Code == "TECHNICIAN_NOT_FOUND")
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

    /// <summary>
    /// Actualiza el estado de una solicitud de cotización.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Actualización de Estado de Solicitud
    /// 
    /// **USO:**
    /// Permite cambiar el estado de una solicitud según el flujo de trabajo.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el ID y el nuevo estado sean válidos
    /// 2. Obtener la solicitud de la base de datos
    /// 3. Verificar transición de estado permitida (reglas de negocio en entidad)
    /// 4. Actualizar estado en la entidad:
    ///    - Pendiente → EnRevision (MarkAsInReview)
    ///    - EnRevision → Aprobada (Approve)
    ///    - Cualquiera → Rechazada (Reject - requiere razón)
    /// 5. Publicar evento de dominio correspondiente
    /// 6. Guardar cambios en base de datos
    /// 7. Retornar confirmación
    /// ```
    /// 
    /// **TRANSICIONES VÁLIDAS:**
    /// - Pendiente → EnRevision
    /// - EnRevision → Aprobada
    /// - Cualquier estado → Rechazada (excepto ya Rechazada)
    /// - NO se puede cambiar manualmente a Pendiente
    /// 
    /// **VALIDACIONES:**
    /// - Estado Rechazada requiere proporcionar razón (reason)
    /// - Solo transiciones válidas según estado actual
    /// - Solicitud debe existir
    /// 
    /// **EVENTOS PUBLICADOS:**
    /// - RequestQuoteInReviewEvent (EnRevision)
    /// - RequestQuoteApprovedEvent (Aprobada)
    /// - RequestQuoteRejectedEvent (Rechazada)
    /// </remarks>
    /// <param name="id">ID de la solicitud</param>
    /// <param name="request">Nuevo estado y razón (si aplica)</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Mensaje de confirmación</returns>
    /// <response code="200">Estado actualizado exitosamente</response>
    /// <response code="400">Datos inválidos o transición no permitida</response>
    /// <response code="404">Solicitud no encontrada</response>
    /// <response code="401">No autenticado</response>
    [HttpPatch("{id:guid}/state")]
    [Authorize(Roles = "Admin,SuperAdmin,ProfesionalTecnico")]
    [SwaggerOperation(
        Summary = "Actualizar estado de solicitud",
        Description = "Cambia el estado de una solicitud de cotización según el flujo de trabajo",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateStateForRequestQuote(
        [FromRoute] Guid id,
        [FromBody] UpdateStateForRequestQuoteRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new UpdateStateForRequestQuoteCommand(
            request.RequestState,
            id,
            request.Reason);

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
        if (result.Error?.Code == "REQUEST_QUOTE_NOT_FOUND")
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
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }

    /// <summary>
    /// Asigna un técnico a una solicitud de cotización.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Asignación de Técnico
    /// 
    /// **USO:**
    /// Permite a un administrador asignar un técnico profesional a una solicitud.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar email del técnico (formato válido)
    /// 2. Buscar técnico por email en la base de datos
    /// 3. Obtener solicitud por número de referencia
    /// 4. Ejecutar validaciones de negocio en la entidad:
    ///    - Técnico debe estar activo
    ///    - Técnico debe tener rol ProfesionalTecnico
    ///    - Solicitud debe estar en estado Aprobada o EnRevision
    /// 5. Asignar técnico a la solicitud
    /// 6. Publicar evento RequestQuoteAssignTechnicianEvent
    /// 7. Enviar notificaciones por email:
    ///    - Al técnico asignado
    ///    - Al cliente de la solicitud
    /// 8. Guardar cambios
    /// 9. Retornar confirmación
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Email debe ser válido y existir
    /// - Usuario debe tener rol ProfesionalTecnico
    /// - Usuario debe estar activo
    /// - Solicitud debe existir
    /// - Solicitud debe estar en estado Aprobada o EnRevision
    /// 
    /// **EVENTO Y NOTIFICACIONES:**
    /// Al asignar, se envían automáticamente emails a:
    /// - Técnico: Notificación de nueva asignación
    /// - Cliente: Información del técnico asignado
    /// </remarks>
    /// <param name="referenceNumber">Número de referencia de la solicitud (formato: DC-YYYY-XXXXXXXX)</param>
    /// <param name="request">Email del técnico a asignar</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Confirmación de asignación</returns>
    /// <response code="200">Técnico asignado exitosamente</response>
    /// <response code="400">Datos inválidos o validación fallida</response>
    /// <response code="404">Solicitud o técnico no encontrado</response>
    /// <response code="401">No autenticado</response>
    [HttpPost("{referenceNumber}/assign-technician")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [SwaggerOperation(
        Summary = "Asignar técnico a solicitud",
        Description = "Asigna un técnico profesional a una solicitud de cotización",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AssignTechnicianToRequestQuote(
        [FromRoute] string referenceNumber,
        [FromBody] AssignTechnicianToRequestQuoteRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new AssignTechnicianToRequestQuoteCommand(
            request.Email,
            referenceNumber);

        // 2. Ejecutar Command a través de MediatR
        var result = await _mediator.Send(command, cancellationToken);

        // 3. Retornar respuesta
        if (result.IsSuccess)
        {
            return Ok(new
            {
                success = true,
                message = $"Técnico asignado exitosamente a la solicitud {referenceNumber}",
                data = result.Value
            });
        }

        // Manejar diferentes tipos de errores basados en el código
        if (result.Error?.Code == "REQUEST_QUOTE_NOT_FOUND" || 
            result.Error?.Code == "EMAIL_NOT_FOUND")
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
            error = result.Error?.Message,
            code = result.Error?.Code
        });
    }


    [HttpPatch("{Id}/request-quote")]
    [SwaggerOperation(
        Summary = "Actualizar solicitud de cotización",
        Description = "Actualiza los detalles de una solicitud de cotización",
        Tags = new[] { "RequestQuotes" })]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateRequestQuote(
        [FromRoute] Guid Id,
        [FromBody] UpdateRequestQuoteRequest request,
        CancellationToken cancellationToken)
    {
        User? technician = null;
        if (request.TechnicianId.HasValue)
        {
            technician = await _userRepository.GetByIdAsync( request.TechnicianId.Value, cancellationToken);
            
            if (technician == null)
            {
                return NotFound(new
                {
                    success = false,
                    error = "El técnico especificado no fue encontrado"
                });
            }
        }

        var command = new UpdateRequestQuoteCommand(
            Id,
            request.Topic,
            request.Price,
            request.Place,
            request.Local,
            request.Space,
            request.Ubication,
            request.ArchitecturalStyle,
            request.Specialities,
            request.Phases,
            request.ReferenceImage,
            technician,
            request.InspectedByTechnician
        );
        
    var result = await _mediator.Send(command, cancellationToken);

    // 4. Retornar respuesta
    if (result.IsSuccess)
    {
        return Ok(new
        {
            success = true,
            message = result.Value.Message
        });
    }

    if (result.Error?.Code == "REQUEST_QUOTE_NOT_FOUND")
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
        error = result.Error?.Message,
        code = result.Error?.Code
    });
    }

    /// <summary>
    /// Obtiene una lista paginada de todas las solicitudes de cotización con filtros opcionales.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Solicitudes - Listado con Filtros y Paginación
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin consultar todas las solicitudes de cotización del sistema con filtros opcionales.
    /// 
    /// **FILTROS DISPONIBLES:**
    /// - `page`: Número de página (default: 1)
    /// - `pageSize`: Elementos por página (default: 10, máx: 100)
    /// - `searchTerm`: Búsqueda por número de referencia (DC-YYYY-XXXXXXXX)
    /// - `status`: Filtro por estado (Pendiente, EnRevision, Aprobada, Rechazada)
    /// - `clientId`: Filtro por cliente específico (GUID)
    /// - `sortBy`: Campo de ordenamiento (ReferenceNumber, CreatedAt, Price, RequestState)
    /// - `sortDescending`: true = descendente (default: true), false = ascendente
    /// 
    /// **EJEMPLOS DE USO:**
    /// ```
    /// GET /api/requestquotes?page=1&amp;pageSize=20
    /// GET /api/requestquotes?searchTerm=DC-2026
    /// GET /api/requestquotes?status=Pendiente&amp;page=1
    /// GET /api/requestquotes?clientId=3fa85f64-5717-4562-b3fc-2c963f66afa6
    /// GET /api/requestquotes?sortBy=Price&amp;sortDescending=false
    /// ```
    /// 
    /// **RESPUESTA:**
    /// Retorna objeto PaginatedList con:
    /// - `items`: Lista de solicitudes (RequestQuoteDto[])
    /// - `totalCount`: Total de registros
    /// - `currentPage`: Página actual
    /// - `totalPages`: Total de páginas
    /// 
    /// **INFORMACIÓN INCLUIDA:**
    /// Cada solicitud retorna:
    /// - Datos completos de la solicitud
    /// - Información del cliente
    /// - Información del técnico asignado (si existe)
    /// - Estado actual, fechas relevantes, precio calculado
    /// </remarks>
    /// <param name="query">Parámetros de consulta con filtros y paginación</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Lista paginada de solicitudes de cotización</returns>
    /// <response code="200">Solicitudes obtenidas exitosamente</response>
    /// <response code="400">Parámetros de consulta inválidos</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Listar solicitudes de cotización con filtros",
        Description = "Obtiene una lista paginada de solicitudes con filtros opcionales. Solo accesible para administradores.",
        Tags = new[] { "RequestQuotes" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAllRequestQuotesQuery query,
        CancellationToken ct)
    {
        var result = await _mediator.Send(query, ct);
        
        if (result.IsFailure)
        {
            return BadRequest(new 
            { 
                success = false,
                error = result.Error?.Message ?? "Error al obtener solicitudes de cotización",
                code = result.Error?.Code
            });
        }

        return Ok(new
        {
            success = true,
            data = result.Value,
            message = $"Se encontraron {result.Value.TotalCount} solicitud(es)"
        });
    }

    /// <summary>
    /// Elimina una solicitud de cotización.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Gestión de Solicitudes - Eliminación con Validaciones
    /// 
    /// **USO:**
    /// Permite a SuperAdmin y Admin eliminar una solicitud de cotización con validaciones específicas.
    /// 
    /// **VALIDACIONES:**
    /// Solo se puede eliminar una solicitud si cumple alguna de estas condiciones:
    /// 1. **Estado Pendiente**: La solicitud aún no ha sido asignada ni revisada
    /// 2. **Estado En Revisión**: La solicitud está siendo evaluada pero no ha sido aprobada
    /// 3. **Estado Rechazada**: La solicitud fue rechazada y no generará proyecto
    /// 4. **Estado Aprobada SIN proyecto asociado**: La solicitud fue aprobada pero el proyecto aún no se ha creado
    /// 
    /// **NO SE PUEDE ELIMINAR SI:**
    /// - La solicitud está Aprobada Y tiene un proyecto asociado
    /// - En este caso, primero se debe eliminar el proyecto antes de eliminar la solicitud
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el ID sea un GUID válido (FluentValidation)
    /// 2. Buscar la solicitud de cotización por ID
    /// 3. Verificar estado:
    ///    - Si estado es Pendiente, EnRevision o Rechazada → Permitir eliminación
    ///    - Si estado es Aprobada:
    ///      a. Verificar si existe proyecto asociado (RequestQuoteId en tabla Projects)
    ///      b. Si tiene proyecto → Rechazar eliminación con error
    ///      c. Si NO tiene proyecto → Permitir eliminación
    ///    - Si estado es cualquier otro → Rechazar con error
    /// 4. Ejecutar eliminación (hard delete)
    /// 5. Guardar cambios en base de datos
    /// 6. Retornar confirmación con número de referencia
    /// ```
    /// 
    /// **RESPUESTAS:**
    /// - 200 OK: Solicitud eliminada exitosamente
    /// - 400 Bad Request: No se puede eliminar (tiene proyecto asociado o estado inválido)
    /// - 404 Not Found: Solicitud no encontrada
    /// - 401 Unauthorized: No autenticado
    /// - 403 Forbidden: No tiene permisos (requiere Admin o SuperAdmin)
    /// 
    /// **EJEMPLO DE USO:**
    /// ```
    /// DELETE /api/requestquotes/3fa85f64-5717-4562-b3fc-2c963f66afa6
    /// ```
    /// </remarks>
    /// <param name="id">ID de la solicitud de cotización a eliminar</param>
    /// <param name="cancellationToken">Token de cancelación para operaciones asíncronas</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="200">Solicitud eliminada exitosamente</response>
    /// <response code="400">No se puede eliminar (tiene proyecto asociado o validación fallida)</response>
    /// <response code="404">Solicitud no encontrada</response>
    /// <response code="401">No autenticado</response>
    /// <response code="403">No autorizado. Se requiere rol SuperAdmin o Admin.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [SwaggerOperation(
        Summary = "Eliminar solicitud de cotización",
        Description = "Elimina una solicitud de cotización con validaciones específicas según su estado y proyectos asociados.",
        Tags = new[] { "RequestQuotes" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteRequestQuote(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        // 1. Crear Command
        var command = new DeleteRequestQuoteCommand(id);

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
        if (result.Error?.Code == "REQUEST_QUOTE_NOT_FOUND")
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


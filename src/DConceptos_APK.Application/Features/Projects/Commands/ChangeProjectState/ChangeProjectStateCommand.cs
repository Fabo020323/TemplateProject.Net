namespace DConceptos_APK.Application.Features.Projects.Commands.ChangeProjectState;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Domain.Enums;
using MediatR;

/// <summary>
/// Comando para cambiar el estado de un proyecto.
/// </summary>
/// <remarks>
/// REGLAS DE NEGOCIO (validadas en Domain):
/// - Solo cambios incrementales: Activo(1) → Completado(2)
/// - No retrocesos: Completado → Activo NO permitido
/// - Cancelado: El proyecto se eliminará del sistema
/// - Completado: Requiere que todas las fases estén completadas
/// - Archivado: No se puede cambiar estado (desarchivar primero)
/// </remarks>
public sealed record ChangeProjectStateCommand(
    Guid ProjectId,
    EstadoProyecto NewState
) : IRequest<Result<MessageResponseDto>>;

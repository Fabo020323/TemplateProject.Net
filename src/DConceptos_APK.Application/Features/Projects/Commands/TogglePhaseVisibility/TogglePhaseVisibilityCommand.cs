namespace DConceptos_APK.Application.Features.Projects.Commands.TogglePhaseVisibility;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using MediatR;

/// <summary>
/// Comando para cambiar la visibilidad de una fase para el cliente.
/// </summary>
/// <remarks>
/// REGLAS DE NEGOCIO:
/// - Solo Admin y SuperAdmin pueden cambiar la visibilidad
/// - No se puede cambiar a un estado que ya tiene
/// - Permite ocultar fases al cliente cuando sea necesario
/// </remarks>
public sealed record TogglePhaseVisibilityCommand(
    Guid ProjectId,
    Guid PhaseId,
    bool IsVisible
) : IRequest<Result<MessageResponseDto>>;

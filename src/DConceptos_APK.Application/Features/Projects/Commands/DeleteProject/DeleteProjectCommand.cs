namespace DConceptos_APK.Application.Features.Projects.Commands.DeleteProject;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using MediatR;

/// <summary>
/// Comando para eliminar un proyecto.
/// </summary>
/// <remarks>
/// Solo se puede eliminar un proyecto si NO está en estado Completado.
/// Los proyectos completados se preservan por auditoría e historial.
/// </remarks>
public sealed record DeleteProjectCommand(Guid ProjectId) : IRequest<Result<MessageResponseDto>>;

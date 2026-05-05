namespace DConceptos_APK.Application.Features.Projects.Commands.MarkAsCompletePhaseToProject;
using MediatR;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;

public sealed record MarkAsCompletePhaseToProjectCommand(
    Guid ProjectId,
    Guid PhaseId
) : IRequest<Result<MessageResponseDto>>;
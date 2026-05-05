namespace DConceptos_APK.Application.Features.Projects.Commands.AssignPhaseToProject;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Application.DTOs;
using MediatR;
public sealed record AssignPhaseToProjectCommand(Guid ProjectId, ProjectPhase Phase): 
    IRequest<Result<ProjectDto>>;
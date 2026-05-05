namespace DConceptos_APK.Application.Features.Projects.Commands.UpdateProject;

using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;

public sealed record UpdateProjectCommand
(
    Guid ProjectId, 
    string? Name,
    string? Description,
    string? CompleteUbication,
    double? AreaMetersSquared,
    DateTime? EstimatedEndDate,
    DateTime? ActualEndDate) 
    : IRequest<Result<ProjectDto>>;

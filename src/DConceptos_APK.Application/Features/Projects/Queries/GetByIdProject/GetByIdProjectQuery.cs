namespace DConceptos_APK.Application.Features.Projects.Queries.GetByIdProject;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common;

public sealed record GetByIdProjectQuery(Guid Id) : IRequest<Result<ProjectDto>>;
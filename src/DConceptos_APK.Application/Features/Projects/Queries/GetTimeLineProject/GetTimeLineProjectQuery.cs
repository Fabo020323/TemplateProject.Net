namespace DConceptos_APK.Application.Features.Projects.Queries.GetTimeLineProject;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common;

public sealed record GetTimeLineProjectQuery(Guid ProjectId) : IRequest<Result<List<TimeLinePhasesProjectDto>>>;
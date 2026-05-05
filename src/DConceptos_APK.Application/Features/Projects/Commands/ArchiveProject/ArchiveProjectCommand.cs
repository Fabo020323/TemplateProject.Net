namespace DConceptos_APK.Application.Features.Projects.Commands.ArchiveProject;
using MediatR;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common;

public sealed record ArchiveProjectCommand(Guid ProjectId,bool IsArchived, string? Reason): IRequest<Result<MessageResponseDto>>;
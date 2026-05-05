namespace DConceptos_APK.Application.Features.Users.Queries.GetById;

using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;

/// <summary>
/// Query para obtener un usuario por su ID.
/// CancellationToken se pasa automáticamente por MediatR, no es parte del record.
/// </summary>
public sealed record GetByIdQuery(Guid UserId) : IRequest<Result<UserDetailDto>>;
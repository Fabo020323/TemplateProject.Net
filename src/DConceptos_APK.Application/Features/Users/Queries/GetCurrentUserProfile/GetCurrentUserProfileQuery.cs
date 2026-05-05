namespace DConceptos_APK.Application.Features.Users.Queries.GetCurrentUserProfile;

using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;

/// <summary>
/// Query para obtener el perfil del usuario actualmente logueado.
/// El UserId se obtiene del JWT token en el handler.
/// </summary>
public sealed record GetCurrentUserProfileQuery(Guid UserId) : IRequest<Result<UserDetailDto>>;

using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;
namespace DConceptos_APK.Application.Features.Users.Commands.CreateUser;

/// <summary>
/// Command para crear un nuevo usuario (uso administrativo).
/// </summary>
public sealed record CreateUserCommand 
(string CompleteName, string Email, string Password, RolUser Rol, string ?Telefono,string? AvatarUrl) 
: IRequest<Result<UserDetailDto>>;
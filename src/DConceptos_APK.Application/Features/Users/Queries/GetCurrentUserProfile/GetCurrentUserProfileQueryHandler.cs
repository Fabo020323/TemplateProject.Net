namespace DConceptos_APK.Application.Features.Users.Queries.GetCurrentUserProfile;

using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common.Interfaces;
using AutoMapper;
using DConceptos_APK.Domain.Repositories;
using Microsoft.Extensions.Logging;
using DConceptos_APK.Application.Common.Errors;

/// <summary>
/// Handler para obtener el perfil del usuario logueado.
/// Retorna información completa del perfil con URL presignada del avatar.
/// </summary>
/// <remarks>
/// FLUJO:
/// 1. Buscar usuario por ID (extraído del JWT en el controller)
/// 2. Si no existe, retornar error de usuario no encontrado
/// 3. Mapear entidad a UserDetailDto
/// 4. Generar URL presignada del avatar si existe
/// 5. Retornar perfil completo
/// </remarks>
public sealed class GetCurrentUserProfileQueryHandler : IRequestHandler<GetCurrentUserProfileQuery, Result<UserDetailDto>>
{
    private readonly IMapper _mapper;
    private readonly IUserRepository _repository;
    private readonly IFileManagementService _fileManagementService;
    private readonly ILogger<GetCurrentUserProfileQueryHandler> _logger;

    public GetCurrentUserProfileQueryHandler(
        IMapper mapper,
        IUserRepository repository,
        IFileManagementService fileManagementService,
        ILogger<GetCurrentUserProfileQueryHandler> logger)
    {
        _mapper = mapper;
        _repository = repository;
        _fileManagementService = fileManagementService;
        _logger = logger;
    }

    public async Task<Result<UserDetailDto>> Handle(
        GetCurrentUserProfileQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Consultando perfil de usuario logueado. UserId: {UserId}",
            request.UserId);

        // Buscar usuario en BD
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning(
                "Usuario logueado no encontrado en BD. UserId: {UserId}",
                request.UserId);
            return Result<UserDetailDto>.Failure(UserErrors.NotFound(request.UserId));
        }

        // Verificar que el usuario esté activo
        if (!user.IsActive)
        {
            _logger.LogWarning(
                "Usuario logueado está inactivo. UserId: {UserId}",
                request.UserId);
            return Result<UserDetailDto>.Failure(UserErrors.InactiveUser());
        }

        _logger.LogDebug(
            "Perfil de usuario encontrado. UserId: {UserId}, Email: {Email}",
            user.Id, user.Email.Value);

        // Mapear a DTO
        var userDetailDto = _mapper.Map<UserDetailDto>(user);

        // Generar URL presignada para el avatar si existe
        if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
        {
            var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
                user.AvatarUrl,
                expiryInDays: 7,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                userDetailDto = userDetailDto with { AvatarUrl = avatarUrl };
                _logger.LogDebug(
                    "URL presignada generada para avatar. UserId: {UserId}",
                    user.Id);
            }
            else
            {
                _logger.LogWarning(
                    "No se pudo generar URL presignada para avatar. UserId: {UserId}, ObjectName: {ObjectName}",
                    user.Id, user.AvatarUrl);
            }
        }

        _logger.LogInformation(
            "Perfil de usuario obtenido exitosamente. UserId: {UserId}",
            request.UserId);

        return Result<UserDetailDto>.Success(userDetailDto);
    }
}

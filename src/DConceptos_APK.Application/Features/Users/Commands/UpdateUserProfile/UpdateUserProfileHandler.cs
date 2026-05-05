using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.Users.Commands.UpdateUserProfile;

/// <summary>
/// Handler para procesar la actualización de perfil de usuario.
/// F005-BE - Actualización de perfil de usuario.
/// </summary>
public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, Result<UpdateUserProfileDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileManagementService _fileManagementService;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateUserProfileHandler> _logger;

    public UpdateUserProfileHandler(
        IApplicationDbContext context,
        IFileManagementService fileManagementService,
        IMapper mapper,
        ILogger<UpdateUserProfileHandler> logger)
    {
        _context = context;
        _fileManagementService = fileManagementService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// FLUJO DE ACTUALIZACIÓN DE PERFIL:
    /// 1. Buscar usuario por ID
    /// 2. Validar que el usuario existe y está activo
    /// 3. Si se proporciona avatar, subirlo a Minio (F141-BE)
    /// 4. Actualizar campos modificados
    /// 5. Guardar cambios en BD
    /// 6. Devolver usuario actualizado
    /// </summary>
    public async Task<Result<UpdateUserProfileDto>> Handle(
        UpdateUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Iniciando actualización de perfil para usuario {UserId}",
                request.UserId);

            // 1. Buscar usuario
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Usuario {UserId} no encontrado", request.UserId);
                return Result<UpdateUserProfileDto>.Failure(
                    Error.NotFound("User.NotFound", "Usuario no encontrado"));
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("Intento de actualizar perfil de usuario inactivo {UserId}", request.UserId);
                return Result<UpdateUserProfileDto>.Failure(
                    Error.Validation("User.Inactive", "No se puede actualizar un usuario inactivo"));
            }

            // 2. Actualizar nombre completo si se proporciona (lanza InvalidValueException si falla)
            if (!string.IsNullOrWhiteSpace(request.NombreCompleto))
            {
                var nombreCompleto = NombreCompleto.Create(request.NombreCompleto);
                user.UpdateNombreCompleto(nombreCompleto);
                
                _logger.LogInformation(
                    "Nombre completo actualizado para usuario {UserId}",
                    request.UserId);
            }

            // 3. Actualizar teléfono si se proporciona
            if (request.Telefono != null) // Puede ser string vacío para eliminar el teléfono
            {
                if (!string.IsNullOrWhiteSpace(request.Telefono))
                {
                    var telefono = Telefono.Create(request.Telefono);
                    user.UpdateTelefono(telefono);
                }
                else
                {
                    // Si se envía vacío, eliminar el teléfono
                    user.UpdateTelefono(null);
                }

                _logger.LogInformation(
                    "Teléfono actualizado para usuario {UserId}",
                    request.UserId);
            }

            // 4. Subir avatar a Minio si se proporciona 
            if (request.AvatarStream != null && 
                !string.IsNullOrWhiteSpace(request.AvatarFileName) && 
                !string.IsNullOrWhiteSpace(request.AvatarContentType))
            {
                try
                {
                    // Subir y reemplazar avatar anterior automáticamente
                    var objectName = await _fileManagementService.UploadAndReplaceAsync(
                        fileStream: request.AvatarStream,
                        fileName: request.AvatarFileName,
                        contentType: request.AvatarContentType,
                        category: "avatar",
                        entityId: request.UserId,
                        previousObjectName: user.AvatarUrl,
                        cancellationToken: cancellationToken);

                    user.UpdateAvatar(objectName);
                    
                    _logger.LogInformation(
                        "Avatar actualizado para usuario {UserId}. ObjectName: {ObjectName}",
                        request.UserId, objectName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Error al procesar avatar para usuario {UserId}",
                        request.UserId);
                    return Result<UpdateUserProfileDto>.Failure(
                        Error.Validation("Avatar.UploadFailed", "Error al subir el avatar. Intente nuevamente."));
                }
            }

            // 5. Guardar cambios en la base de datos
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Perfil actualizado exitosamente para usuario {UserId}",
                request.UserId);

            // 6. Retornar usuario actualizado con URL presignada del avatar
            var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
                user.AvatarUrl,
                expiryInDays: 7,
                cancellationToken);

            var dto = new UpdateUserProfileDto
            {
                Id = user.Id,
                NombreCompleto = user.NombreCompleto.Value,
                Email = user.Email.Value,
                Telefono = user.Telefono?.Value,
                AvatarUrl = avatarUrl, // URL presignada o null
                UpdatedAt = user.UpdatedAt ?? DateTime.UtcNow
            };

            return Result<UpdateUserProfileDto>.Success(dto);
        }
        catch (InvalidValueException ex)
        {
            _logger.LogWarning(ex,
                "Error de validación al actualizar perfil de usuario {UserId}",
                request.UserId);
            return Result<UpdateUserProfileDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            _logger.LogWarning(ex,
                "Violación de regla de negocio al actualizar perfil de usuario {UserId}",
                request.UserId);
            return Result<UpdateUserProfileDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex,
                "Error de dominio al actualizar perfil de usuario {UserId}",
                request.UserId);
            return Result<UpdateUserProfileDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al actualizar perfil de usuario {UserId}",
                request.UserId);
            return Result<UpdateUserProfileDto>.Failure(
                Error.Validation("UpdateProfile.Failed", "Error al actualizar el perfil"));
        }
    }
}

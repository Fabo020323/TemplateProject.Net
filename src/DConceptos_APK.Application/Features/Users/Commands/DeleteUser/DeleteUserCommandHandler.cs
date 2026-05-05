namespace DConceptos_APK.Application.Features.Users.Commands.DeleteUser;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

/// <summary>
/// Handler para procesar el comando DeleteUser.
/// </summary>
/// <remarks>
/// FLUJO:
/// 1. Buscar usuario por ID
/// 2. Validar que el usuario existe
/// 3. Validar que no es un SuperAdmin (no se pueden eliminar)
/// 4. Eliminar usuario del repositorio (hard delete)
/// 5. Guardar cambios en la base de datos
/// 6. Retornar respuesta exitosa
/// 
/// IMPORTANTE:
/// - Eliminación física permanente de la base de datos
/// - No se publican eventos de dominio (el usuario ya no existe)
/// - Acción irreversible
/// </remarks>
public sealed class DeleteUserCommandHandler 
    : IRequestHandler<DeleteUserCommand, Result<DeleteUserResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<DeleteUserCommandHandler> _logger;

    public DeleteUserCommandHandler(
        IUserRepository userRepository,
        IApplicationDbContext context,
        ILogger<DeleteUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<DeleteUserResponse>> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Iniciando eliminación de usuario con ID: {UserId}", request.UserId);

            // 1. Buscar usuario por ID
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Usuario con ID {UserId} no encontrado", request.UserId);
                return Result<DeleteUserResponse>.Failure(
                    Error.NotFound(
                        "USER_NOT_FOUND",
                        $"No se encontró el usuario con ID {request.UserId}"));
            }

            // 2. Validar que no es un SuperAdmin
            if (user.Rol == RolUser.SuperAdmin)
            {
                _logger.LogWarning(
                    "Intento de eliminar SuperAdmin bloqueado. UserId: {UserId}", 
                    request.UserId);
                
                return Result<DeleteUserResponse>.Failure(
                    Error.Validation(
                        "CANNOT_DELETE_SUPERADMIN",
                        "No se puede eliminar un usuario con rol SuperAdmin"));
            }

            // 3. Eliminar usuario físicamente del repositorio
            _userRepository.Remove(user);

            // 4. Guardar cambios (eliminación permanente)
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Usuario eliminado permanentemente. UserId: {UserId}, Email: {Email}",
                user.Id,
                user.Email.Value);

            // 5. Retornar respuesta
            var response = new DeleteUserResponse(
                user.Id,
                user.Email.Value,
                $"Usuario {user.NombreCompleto.Value} ha sido eliminado permanentemente del sistema");

            return Result<DeleteUserResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error al eliminar usuario con ID: {UserId}",
                request.UserId);

            return Result<DeleteUserResponse>.Failure(
                Error.Unexpected(
                    "USER_DELETE_ERROR",
                    $"Error inesperado al eliminar el usuario: {ex.Message}"));
        }
    }
}

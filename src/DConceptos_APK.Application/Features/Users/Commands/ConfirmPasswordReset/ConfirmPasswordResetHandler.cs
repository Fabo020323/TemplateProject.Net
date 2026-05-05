namespace DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

/// <summary>
/// Handler para confirmar reseteo de contraseña.
/// </summary>
/// <remarks>
/// Flujo de ejecución:
/// 1. Busca token en base de datos
/// 2. Valida que token no esté usado ni expirado
/// 3. Obtiene usuario asociado al token
/// 4. Verifica que usuario esté activo
/// 5. Hashea nueva contraseña
/// 6. Actualiza password del usuario (dispara evento UserChangePasswordEvent)
/// 7. Marca token como usado
/// 8. Persiste cambios
/// 9. Retorna éxito
/// 
/// NOTA: El email de confirmación se envía automáticamente mediante 
/// UserChangePasswordEventHandler cuando se publica el evento.
/// </remarks>
public sealed class ConfirmPasswordResetHandler
    : IRequestHandler<ConfirmPasswordResetCommand, Result<string>>
{
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<ConfirmPasswordResetHandler> _logger;

    public ConfirmPasswordResetHandler(
        IPasswordResetTokenRepository tokenRepository,
        IUserRepository userRepository,
        IPasswordService passwordService,
        IApplicationDbContext context,
        ILogger<ConfirmPasswordResetHandler> logger)
    {
        _tokenRepository = tokenRepository;
        _userRepository = userRepository;
        _passwordService = passwordService;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<string>> Handle(
        ConfirmPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Buscar token en base de datos
        var resetToken = await _tokenRepository.GetByTokenAsync(
            request.Token,
            cancellationToken);

        if (resetToken == null)
        {
            return Result<string>.Failure(Error.Validation(
                "Token.Invalid",
                "El token de recuperación no es válido o ha expirado."));
        }

        // 2. Validar que el token no esté usado ni expirado
        if (!resetToken.IsValid(DateTime.UtcNow))
        {
            return Result<string>.Failure(Error.Validation(
                "Token.Expired",
                "El token de recuperación ha expirado. Solicita uno nuevo."));
        }

        // 3. Obtener usuario asociado al token
        var user = await _userRepository.GetByIdAsync(
            resetToken.UserId,
            cancellationToken);

        if (user == null)
        {
            return Result<string>.Failure(Error.NotFound(
                "User.NotFound",
                "Usuario no encontrado."));
        }

        // 4. Verificar que el usuario esté activo
        if (!user.IsActive )
        {
            return Result<string>.Failure(Error.Validation(
                "User.Inactive",
                "La cuenta de usuario está desactivada."));
        }

        // 5. Hashear nueva contraseña
        var hashedPassword = _passwordService.HashPassword(request.NewPassword);

        // 6. Actualizar contraseña del usuario (publica UserChangePasswordEvent)
        user.ActualizarPassword(hashedPassword);

        // 7. Marcar token como usado
        resetToken.MarkUsed();

        // 8. Persistir cambios (esto dispara el evento y envía email automáticamente)
        _userRepository.Update(user);
        _tokenRepository.Update(resetToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Contraseña actualizada exitosamente para usuario {UserId}. Email de confirmación enviado por evento.",
            user.Id);

        // 9. Retornar éxito
        return Result<string>.Success("Contraseña actualizada correctamente.");
    }
}
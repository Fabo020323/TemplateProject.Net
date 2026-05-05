using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Exceptions;

namespace DConceptos_APK.Application.Features.Users.Commands.ChangePassword;

/// <summary>
/// Handler para cambiar la contraseña de un usuario.
/// </summary>
public sealed class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Result<PasswordOperationResponseDto>>
{
    private readonly IUserRepository _userService;
    private readonly IPasswordService _passwordService;
    private readonly IApplicationDbContext _context;

    public ChangePasswordHandler(IUserRepository userService, IPasswordService passwordService, IApplicationDbContext context)
    {
        _userService = userService;
        _passwordService = passwordService;
        _context = context;
    }

    public async Task<Result<PasswordOperationResponseDto>> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        try
        {
            // 1. Crear Email value object (puede lanzar InvalidValueException)
            var email = Email.Create(request.Email);

            // 2. Buscar usuario por email
            var user = await _userService.GetByEmailAsync(email, ct);
            if (user == null)
            {
                return Result<PasswordOperationResponseDto>.Failure(
                    Error.NotFound("USER_NOT_FOUND", $"No se encontró un usuario con el email '{request.Email}'"));
            }

            // 3. Verificar que el usuario esté activo
            if (!user.IsActive)
            {
                return Result<PasswordOperationResponseDto>.Failure(
                    Error.Unauthorized("USER_INACTIVE", "El usuario está inactivo"));
            }

            // 4. Verificar la contraseña actual
            var isPasswordValid = _passwordService.VerifyPassword(user.PasswordHash, request.CurrentPassword);
            if (!isPasswordValid)
            {
                return Result<PasswordOperationResponseDto>.Failure(
                    Error.Unauthorized("INCORRECT_PASSWORD", "La contraseña actual es incorrecta"));
            }

            // 5. Validar que la nueva contraseña sea diferente a la actual (Regla de negocio)
            if (request.CurrentPassword.Equals(request.NewPassword))
            {
                return Result<PasswordOperationResponseDto>.Failure(
                    Error.Validation("SAME_PASSWORD", "La nueva contraseña debe ser diferente a la actual"));
            }

            // NOTA: La validación de NewPassword == ConfirmNewPassword ya está en el Validator
            // No es necesario duplicarla aquí

            // 6. Hashear la nueva contraseña
            var newPasswordHash = _passwordService.HashPassword(request.NewPassword);

            // 7. Actualizar contraseña usando método de dominio
            user.ActualizarPassword(newPasswordHash);
            await _context.SaveChangesAsync(ct);

            // 8. Retornar respuesta exitosa (SIN exponer contraseñas)
            return Result<PasswordOperationResponseDto>.Success(
                new PasswordOperationResponseDto(
                    Success: true,
                    Message: "Contraseña actualizada correctamente"
                ));
        }
        catch (InvalidValueException ex)
        {
            return Result<PasswordOperationResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<PasswordOperationResponseDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<PasswordOperationResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
    }

}
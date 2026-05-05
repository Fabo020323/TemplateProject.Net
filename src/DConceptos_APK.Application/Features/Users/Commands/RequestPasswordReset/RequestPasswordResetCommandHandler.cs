using System.Threading.Tasks;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;


namespace DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;

/// <summary>
/// Handler para solicitar reseteo de contraseña.
/// </summary>
public sealed class RequestPasswordResetCommandHandler : IRequestHandler<RequestPasswordResetCommand, Result<PasswordOperationResponseDto>>
{
    private readonly IPasswordResetTokenRepository _resetPassword;
    private readonly IUserRepository _repository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<RequestPasswordResetCommandHandler> _logger;

    public RequestPasswordResetCommandHandler( IPasswordResetTokenRepository resetPassword, 
    IUserRepository repository, IApplicationDbContext context, ILogger<RequestPasswordResetCommandHandler> logger)
    {
        _resetPassword = resetPassword;
        _repository = repository;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<PasswordOperationResponseDto>> Handle(RequestPasswordResetCommand request, CancellationToken ct)
    {
        try
        {
            const string securityMessage = "Si el email existe, se enviará un link de recuperación.";
            
            // Crear Email value object (lanza InvalidValueException si falla)
            var email = Email.Create(request.email);
            var user = await _repository.GetByEmailAsync(email, ct);
            
            // Por seguridad, siempre retornar el mismo mensaje (no revelar si el email existe)
            if(user == null )
            {
                return Result<PasswordOperationResponseDto>.Success(
                    new PasswordOperationResponseDto(Success: true, Message: securityMessage));
            }
            
            if(!user.IsActive)
            {
                return Result<PasswordOperationResponseDto>.Success(
                    new PasswordOperationResponseDto(Success: true, Message: securityMessage));
            }
            
            // Invalidar tokens anteriores
            await _resetPassword.InvalidateAllActiveTokensAsync(user.Id, ct);

            // Crear nuevo token (publica evento automáticamente)
            var passwordResetToken = PasswordResetToken.Create(user.Id, user.Email.Value);
            _resetPassword.Add(passwordResetToken);
            
            // Guardar cambios (esto dispara el evento y envía email automáticamente)
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Token de recuperación creado para usuario {UserId}. Email enviado por evento.",
                user.Id);
            
            // Retornar mensaje genérico de éxito
            return Result<PasswordOperationResponseDto>.Success(
                new PasswordOperationResponseDto(Success: true, Message: securityMessage));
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
        
    
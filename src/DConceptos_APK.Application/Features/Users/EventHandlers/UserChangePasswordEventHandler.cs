using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.User;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.Users.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando un usuario cambia su contraseña.
/// Envía email de confirmación de cambio de contraseña.
/// </summary>
public class UserChangePasswordEventHandler 
    : INotificationHandler<DomainEventNotification<UserChangePasswordEvent>>
{
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserChangePasswordEventHandler> _logger;

    public UserChangePasswordEventHandler(
        IEmailService emailService,
        IUserRepository userRepository,
        ILogger<UserChangePasswordEventHandler> logger)
    {
        _emailService = emailService;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<UserChangePasswordEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "Procesando evento UserChangePasswordEvent para usuario {UserId}",
            evt.UserId);

        try
        {
            // Obtener datos del usuario para el email
            var user = await _userRepository.GetByIdAsync(evt.UserId, cancellationToken);
            
            if (user == null)
            {
                _logger.LogWarning(
                    "No se encontró usuario {UserId} al procesar evento de cambio de contraseña",
                    evt.UserId);
                return;
            }

            // Enviar email de confirmación
            var subject = "Contraseña actualizada - DConceptos";
            var body = $@"
                <h2>Contraseña actualizada</h2>
                <p>Hola {user.NombreCompleto.Value},</p>
                <p>Tu contraseña ha sido actualizada exitosamente el {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC.</p>
                <p><strong>Si no realizaste este cambio, contacta inmediatamente a soporte.</strong></p>
                <br>
                <p>Equipo de DConceptos</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email.Value,
                subject,
                body,
                cancellationToken);

            _logger.LogInformation(
                "Email de confirmación de cambio de contraseña enviado a {Email}",
                user.Email.Value);
        }
        catch (Exception ex)
        {
            // Log del error pero no fallar la transacción
            _logger.LogError(ex,
                "Error enviando email de confirmación de cambio de contraseña para usuario {UserId}",
                evt.UserId);
        }
    }
}

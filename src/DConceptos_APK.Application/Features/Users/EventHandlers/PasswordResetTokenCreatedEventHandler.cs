using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.PasswordResetToken;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.Users.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando se crea un token de reseteo de contraseña.
/// Envía el email con el link de recuperación al usuario.
/// </summary>
public class PasswordResetTokenCreatedEventHandler 
    : INotificationHandler<DomainEventNotification<PasswordResetTokenCreatedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<PasswordResetTokenCreatedEventHandler> _logger;

    public PasswordResetTokenCreatedEventHandler(
        IEmailService emailService,
        ILogger<PasswordResetTokenCreatedEventHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<PasswordResetTokenCreatedEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "Procesando evento PasswordResetTokenCreatedEvent para usuario {UserId}",
            evt.UserId);

        try
        {
            // Enviar email con link de recuperación
            await _emailService.SendPasswordResetEmailAsync(
                evt.Email,
                evt.Token,
                cancellationToken);

            _logger.LogInformation(
                "Email de recuperación de contraseña enviado exitosamente a {Email}",
                evt.Email);
        }
        catch (Exception ex)
        {
            // Log del error pero no fallar la transacción
            // El usuario puede solicitar otro token si no recibe el email
            _logger.LogError(ex,
                "Error enviando email de recuperación a {Email}",
                evt.Email);
        }
    }
}

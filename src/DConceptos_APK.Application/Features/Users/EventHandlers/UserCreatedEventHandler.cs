using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.User;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.Users.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando se crea un nuevo usuario.
/// Envía email de bienvenida al usuario registrado.
/// </summary>
public class UserCreatedEventHandler 
    : INotificationHandler<DomainEventNotification<UserCreatedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<UserCreatedEventHandler> _logger;

    public UserCreatedEventHandler(
        IEmailService emailService,
        ILogger<UserCreatedEventHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<UserCreatedEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "Procesando evento UserCreatedEvent para usuario {UserId} con email {Email}",
            evt.UserId, evt.Email);

        try
        {
            // Enviar email de bienvenida
            var subject = "¡Bienvenido a DConceptos!";
            var body = $@"
                <h2>Bienvenido a DConceptos</h2>
                <p>Tu cuenta ha sido creada exitosamente.</p>
                <p><strong>Email:</strong> {evt.Email}</p>
                <p><strong>Rol:</strong> {evt.Rol}</p>
                <p>Puedes iniciar sesión ahora con tus credenciales.</p>
                <br>
                <p>¡Gracias por confiar en nosotros!</p>
            ";

            await _emailService.SendEmailAsync(
                evt.Email,
                subject,
                body,
                cancellationToken);

            _logger.LogInformation(
                "Email de bienvenida enviado exitosamente a {Email}",
                evt.Email);
        }
        catch (Exception ex)
        {
            // Log del error pero no fallar la transacción
            _logger.LogError(ex,
                "Error enviando email de bienvenida a {Email}",
                evt.Email);
        }
    }
}

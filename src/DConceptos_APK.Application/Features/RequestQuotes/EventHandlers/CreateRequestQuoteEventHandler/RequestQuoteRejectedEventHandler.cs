using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.RequestQuote;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.RequestQuotes.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando una solicitud de cotización es rechazada.
/// Notifica al cliente del rechazo con la razón correspondiente.
/// </summary>
public class RequestQuoteRejectedEventHandler 
    : INotificationHandler<DomainEventNotification<RequestQuoteRejectedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<RequestQuoteRejectedEventHandler> _logger;
    // TODO: Agregar IRequestQuoteRepository cuando exista

    public RequestQuoteRejectedEventHandler(
        IEmailService emailService,
        IUserRepository userRepository,
        ILogger<RequestQuoteRejectedEventHandler> logger)
    {
        _emailService = emailService;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RequestQuoteRejectedEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "Procesando evento RequestQuoteRejectedEvent para solicitud {RequestQuoteId}",
            evt.RequestQuoteId);

        try
        {
            // El evento ya tiene el RequestQuoteId
            // Por ahora obtenemos solo el usuario del evento
            var user = await _userRepository.GetByIdAsync(evt.UserId, cancellationToken);
            
            if (user == null)
            {
                _logger.LogWarning(
                    "No se encontró usuario al procesar evento de rechazo de solicitud {RequestQuoteId}",
                    evt.RequestQuoteId);
                return;
            }

            // Enviar email de rechazo al cliente
            var subject = "Solicitud de cotización rechazada - DConceptos";
            var body = $@"
                <h2>Actualización sobre tu solicitud</h2>
                <p>Hola {user.NombreCompleto.Value},</p>
                <p>Lamentamos informarte que tu solicitud de cotización ha sido <strong>RECHAZADA</strong>.</p>
                <p><strong>Razón del rechazo:</strong></p>
                <p>{evt.RejectionReason}</p>
                <p>Si tienes preguntas o deseas realizar una nueva solicitud con ajustes, no dudes en contactarnos.</p>
                <br>
                <p>Equipo de DConceptos</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email.Value,
                subject,
                body,
                cancellationToken);

            _logger.LogInformation(
                "Email de rechazo enviado al cliente {Email}",
                user.Email.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error procesando evento RequestQuoteRejectedEvent para solicitud {RequestQuoteId}",
                evt.RequestQuoteId);
        }
    }
}

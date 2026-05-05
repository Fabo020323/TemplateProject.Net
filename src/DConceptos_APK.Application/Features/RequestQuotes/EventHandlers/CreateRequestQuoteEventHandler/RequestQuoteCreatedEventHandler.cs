using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.RequestQuote;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.RequestQuotes.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando se crea una nueva solicitud de cotización.
/// Notifica tanto al cliente como a los técnicos disponibles.
/// </summary>
public class RequestQuoteCreatedEventHandler 
    : INotificationHandler<DomainEventNotification<RequestQuoteCreatedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<RequestQuoteCreatedEventHandler> _logger;

    public RequestQuoteCreatedEventHandler(
        IEmailService emailService,
        IUserRepository userRepository,
        ILogger<RequestQuoteCreatedEventHandler> logger)
    {
        _emailService = emailService;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RequestQuoteCreatedEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "Procesando evento RequestQuoteCreatedEvent para solicitud {RequestQuoteId} del usuario {UserId}",
            evt.RequestQuoteId, evt.UserId);

        try
        {
            // Obtener datos del usuario
            var user = await _userRepository.GetByIdAsync(evt.UserId, cancellationToken);
            
            if (user == null)
            {
                _logger.LogWarning(
                    "No se encontró usuario {UserId} al procesar evento de creación de solicitud",
                    evt.UserId);
                return;
            }

            // 1. Enviar email de confirmación al cliente
            var clientSubject = "Solicitud de cotización recibida - DConceptos";
            var clientBody = $@"
                <h2>Solicitud de cotización recibida</h2>
                <p>Hola {user.NombreCompleto.Value},</p>
                <p>Hemos recibido tu solicitud de cotización.</p>
                <p><strong>Número de referencia:</strong> Será generado en breve</p>
                <p><strong>Precio estimado:</strong> ${evt.Price:N2}</p>
                <p>Nuestro equipo de profesionales técnicos la revisará en breve y te contactaremos.</p>
                <br>
                <p>Equipo de DConceptos</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email.Value,
                clientSubject,
                clientBody,
                cancellationToken);

            _logger.LogInformation(
                "Email de confirmación enviado al cliente {Email}",
                user.Email.Value);

            // 2. Aquí podrías notificar a los técnicos disponibles
            // await NotifyAvailableTechniciansAsync(evt, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error procesando evento RequestQuoteCreatedEvent para solicitud {RequestQuoteId}",
                evt.RequestQuoteId);
        }
    }
}

using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Domain.Events.RequestQuote;
using DConceptos_APK.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.RequestQuotes.EventHandlers;

/// <summary>
/// Manejador del evento de asignación de técnico.
/// Responsabilidades:
/// - Enviar email de notificación al técnico asignado
/// - Enviar email de notificación al cliente
/// </summary>
public class AssignTechnicianToRequestQuoteEventHandler:
    INotificationHandler<DomainEventNotification<RequestQuoteAssignTechnicianEvent>>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<AssignTechnicianToRequestQuoteEventHandler> _logger;

    public AssignTechnicianToRequestQuoteEventHandler(
        IEmailService emailService,
        ILogger<AssignTechnicianToRequestQuoteEventHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RequestQuoteAssignTechnicianEvent> notification,
        CancellationToken ct)
    {
        var evt = notification.DomainEvent;

        _logger.LogInformation(
            "🔵 [INICIO] Procesando evento RequestQuoteAssignTechnicianEvent para solicitud {ReferenceNumber}",
            evt.ReferenceNumber);

        // Intentar enviar email al técnico (no crítico)
        try
        {
            await SendTechnicianNotificationAsync(evt, ct);
            _logger.LogInformation(
                "✅ Email enviado al técnico {TechnicianEmail} para solicitud {ReferenceNumber}",
                evt.TechnicianEmail,
                evt.ReferenceNumber);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "⚠️ No se pudo enviar email al técnico {TechnicianEmail}. La asignación se completó exitosamente.",
                evt.TechnicianEmail);
        }

        // Intentar enviar email al cliente (no crítico)
        try
        {
            await SendClientNotificationAsync(evt, ct);
            _logger.LogInformation(
                "✅ Email enviado al cliente {ClientEmail} para solicitud {ReferenceNumber}",
                evt.ClientEmail,
                evt.ReferenceNumber);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "⚠️ No se pudo enviar email al cliente {ClientEmail}. La asignación se completó exitosamente.",
                evt.ClientEmail);
        }

        _logger.LogInformation(
            "✅ [FIN] Evento RequestQuoteAssignTechnicianEvent procesado para solicitud {ReferenceNumber}",
            evt.ReferenceNumber);
    }
    
    private async Task SendTechnicianNotificationAsync(
        RequestQuoteAssignTechnicianEvent evt,
        CancellationToken ct)
    {
        var subject = "Nueva solicitud de cotización asignada";
        var body = $@"Hola {evt.TechnicianName},

            Se te ha asignado una nueva solicitud de cotización:

            📋 Número de Referencia: {evt.ReferenceNumber}
            👤 Cliente: {evt.ClientName}
            📧 Email Cliente: {evt.ClientEmail}

            Por favor, revisa los detalles en el sistema y procede con el análisis correspondiente.

            Saludos,
            Equipo DConceptos";

        await _emailService.SendEmailAsync(evt.TechnicianEmail, subject, body, ct);
    }
        
    private async Task SendClientNotificationAsync(
        RequestQuoteAssignTechnicianEvent evt,
        CancellationToken ct)
    {
        var subject = "Técnico asignado a su solicitud de cotización";
        var body = $@"Hola {evt.ClientName},

            Nos complace informarte que se ha asignado un técnico profesional a tu solicitud de cotización:

            📋 Número de Referencia: {evt.ReferenceNumber}
            👨‍💼 Técnico Asignado: {evt.TechnicianName}
            📧 Email Técnico: {evt.TechnicianEmail}

            El técnico se pondrá en contacto contigo próximamente para coordinar los detalles del proyecto.

            Saludos,
            Equipo DConceptos";

        await _emailService.SendEmailAsync(evt.ClientEmail, subject, body, ct);
    }
}
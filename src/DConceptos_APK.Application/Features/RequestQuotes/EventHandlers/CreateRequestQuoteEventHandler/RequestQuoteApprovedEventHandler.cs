using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Events.RequestQuote;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using DConceptos_APK.Domain.Entities;

namespace DConceptos_APK.Application.Features.RequestQuotes.EventHandlers;

/// <summary>
/// Handler que se ejecuta cuando una solicitud de cotización es aprobada.
/// Notifica al cliente de la aprobación.
/// IMPORTANTE: Aquí también se debería crear el Proyecto automáticamente.
/// </summary>
public class RequestQuoteApprovedEventHandler 
    : INotificationHandler<DomainEventNotification<RequestQuoteApprovedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<RequestQuoteApprovedEventHandler> _logger;
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _dbContext;

    public RequestQuoteApprovedEventHandler(
        IEmailService emailService,
        IUserRepository userRepository,
        ILogger<RequestQuoteApprovedEventHandler> logger,
        IRequestQuoteRepository requestQuoteRepository,
        IProjectRepository projectRepository,
        IApplicationDbContext dbContext)
    {
        _emailService = emailService;
        _userRepository = userRepository;
        _logger = logger;
        _dbContext = dbContext;
        _requestQuoteRepository = requestQuoteRepository;
        _projectRepository = projectRepository;
    }

    public async Task Handle(
        DomainEventNotification<RequestQuoteApprovedEvent> notification,
        CancellationToken cancellationToken)
    {
        var evt = notification.DomainEvent;
        
        _logger.LogInformation(
            "🔵 [INICIO] Procesando evento RequestQuoteApprovedEvent para solicitud {RequestQuoteId}",
            evt.RequestQuoteId);

        try
        {
            var ct = CancellationToken.None;
            
            // Obtener datos del usuario
            _logger.LogInformation("🔵 [PASO 1] Obteniendo usuario {UserId}", evt.UserId);
            var user = await _userRepository.GetByIdAsync(evt.UserId, ct);
            
            if (user == null)
            {
                _logger.LogWarning(
                    "⚠️ No se encontró usuario {UserId} al procesar evento de aprobación",
                    evt.UserId);
                return;
            }

            _logger.LogInformation("🔵 [PASO 2] Usuario {Email} encontrado, enviando email", user.Email.Value);
            
            // 1. Enviar email de aprobación al cliente
            var subject = "¡Solicitud de cotización APROBADA! - DConceptos";
            var body = $@"
                <h2>¡Tu solicitud ha sido aprobada!</h2>
                <p>Hola {user.NombreCompleto.Value},</p>
                <p>Nos complace informarte que tu solicitud de cotización ha sido <strong>APROBADA</strong>.</p>
                <p><strong>Precio aprobado:</strong> ${evt.ApprovedPrice:N2}</p>
                <p>Se ha creado un proyecto automáticamente y nuestro equipo comenzará a trabajar en breve.</p>
                <p>Te mantendremos informado del progreso.</p>
                <br>
                <p>¡Gracias por confiar en DConceptos!</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email.Value,
                subject,
                body,
                cancellationToken);

            _logger.LogInformation("✅ [PASO 3] Email enviado correctamente a {Email}", user.Email.Value);

            // 2. Crear Proyecto automáticamente
            _logger.LogInformation("🔵 [PASO 4] Obteniendo RequestQuote {RequestQuoteId}", evt.RequestQuoteId);
            var requestQuote = await _requestQuoteRepository.GetByIdAsync(
                evt.RequestQuoteId, 
                ct);
            
            if (requestQuote == null)
            {
                _logger.LogWarning(
                    "⚠️ No se encontró la solicitud {RequestQuoteId} al procesar evento de aprobación",
                    evt.RequestQuoteId);
                return;
            }

            _logger.LogInformation("🔵 [PASO 5] RequestQuote encontrado, creando Project");
            
            // Crear proyecto desde la solicitud aprobada
            var project = Project.Create(requestQuote);
            
            _logger.LogInformation("🔵 [PASO 6] Project creado con Id {ProjectId}, agregando al repositorio", project.Id);
            
            _projectRepository.Add(project);
            
            _logger.LogInformation(
                "✅ [FIN] Proyecto {ProjectId} creado automáticamente para solicitud {RequestQuoteId}. Referencia: {ReferenceId}",
                project.Id,
                evt.RequestQuoteId,
                project.ReferenceIdProject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "❌ [ERROR] Error procesando evento RequestQuoteApprovedEvent para solicitud {RequestQuoteId}",
                evt.RequestQuoteId);
            throw; 
        }
    }
}

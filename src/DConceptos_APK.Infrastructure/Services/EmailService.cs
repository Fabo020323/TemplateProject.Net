// Infrastructure/Services/EmailService.cs
namespace DConceptos_APK.Infrastructure.Services;

using DConceptos_APK.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

/// <summary>
/// Implementación del servicio de email usando SMTP.
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");
        var host = smtpSettings["Host"];
        var port = int.Parse(smtpSettings["Port"] ?? "587");
        var username = smtpSettings["Username"];
        var password = smtpSettings["Password"];
        var from = smtpSettings["From"];

        // LOG TEMPORAL para diagnosticar
        _logger.LogInformation(
            "🔧 [SMTP CONFIG] Host={Host}, Port={Port}, Username={Username}, PasswordLength={PasswordLength}, From={From}",
            host, port, username, password?.Length ?? 0, from);

        try
        {
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(username, password)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(from ?? username!),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            
            mailMessage.To.Add(to);

            await client.SendMailAsync(mailMessage, ct);
            
            _logger.LogInformation("Email enviado exitosamente a {To}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar email a {To}", to);
            throw;
        }
    }

    public async Task SendWelcomeEmailAsync(string to, string userName, CancellationToken ct = default)
    {
        var subject = "¡Bienvenido a DConceptos!";
        var body = $@"
            <h1>Bienvenido {userName}</h1>
            <p>Tu cuenta ha sido creada exitosamente.</p>
            <p>Ya puedes acceder a la plataforma DConceptos.</p>
        ";
        
        await SendEmailAsync(to, subject, body, ct);
    }

    public async Task SendPasswordResetEmailAsync(string to, string resetToken, CancellationToken ct = default)
    {
        var subject = "Recuperación de contraseña - DConceptos";
        var body = $@"
            <h1>Recuperación de contraseña</h1>
            <p>Recibimos una solicitud para restablecer tu contraseña.</p>
            <p>Token de recuperación: <strong>{resetToken}</strong></p>
            <p>Este token expira en 24 horas.</p>
        ";
        
        await SendEmailAsync(to, subject, body, ct);
    }

    public async Task SendProjectAssignedEmailAsync(string to, string projectName, CancellationToken ct = default)
    {
        var subject = $"Nuevo proyecto asignado: {projectName}";
        var body = $@"
            <h1>Proyecto Asignado</h1>
            <p>Se te ha asignado el proyecto: <strong>{projectName}</strong></p>
            <p>Accede a la plataforma para ver los detalles.</p>
        ";
        
        await SendEmailAsync(to, subject, body, ct);
    }
}
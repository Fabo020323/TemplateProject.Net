// Application/Common/Interfaces/IEmailService.cs
namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio para envío de emails.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envía un email a un destinatario.
    /// </summary>
    Task SendEmailAsync(string to, string subject, string body, CancellationToken ct = default);
    
    /// <summary>
    /// Envía email de bienvenida a usuario nuevo.
    /// </summary>
    Task SendWelcomeEmailAsync(string to, string userName, CancellationToken ct = default);
    
    /// <summary>
    /// Envía email de recuperación de contraseña.
    /// </summary>
    Task SendPasswordResetEmailAsync(string to, string resetToken, CancellationToken ct = default);
    
    /// <summary>
    /// Envía notificación de proyecto asignado.
    /// </summary>
    Task SendProjectAssignedEmailAsync(string to, string projectName, CancellationToken ct = default);
}
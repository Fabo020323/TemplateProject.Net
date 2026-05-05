using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.PasswordResetToken;

/// <summary>
/// Evento publicado cuando se crea un nuevo token de reseteo de contraseña.
/// </summary>
public class PasswordResetTokenCreatedEvent : IDomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public string Token { get; }
    public DateTime OccurredOn { get; }

    public PasswordResetTokenCreatedEvent(Guid userId, string email, string token)
    {
        UserId = userId;
        Email = email;
        Token = token;
        OccurredOn = DateTime.UtcNow;
    }
}

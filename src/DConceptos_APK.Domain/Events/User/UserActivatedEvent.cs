using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.User
{
    /// <summary>
    /// Evento publicado cuando un usuario es activado.
    /// </summary>
    public class UserActivatedEvent : IDomainEvent
    {
        public Guid UserId { get; }
        public string Email { get; }
        public DateTime OccurredOn { get; }

        public UserActivatedEvent(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
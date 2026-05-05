using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.User
{
    /// <summary>
    /// Evento publicado cuando un usuario cambia su contraseña.
    /// </summary>
    public class UserChangePasswordEvent : IDomainEvent
    {
        public Guid UserId { get; }
        public DateTime OccurredOn { get; }

        public UserChangePasswordEvent(Guid userId)
        {
            UserId = userId;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
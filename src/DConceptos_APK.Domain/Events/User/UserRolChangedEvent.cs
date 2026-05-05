using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;

namespace DConceptos_APK.Domain.Events.User
{
    /// <summary>
    /// Evento publicado cuando un usuario cambia de rol.
    /// </summary>
    public class UserRolChangedEvent : IDomainEvent
    {
        public Guid UserId { get; }
        public RolUser OldRol { get; }
        public RolUser NewRol { get; }
        public DateTime OccurredOn { get; }

        public UserRolChangedEvent(Guid userId, RolUser oldRol, RolUser newRol)
        {
            UserId = userId;
            OldRol = oldRol;
            NewRol = newRol;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
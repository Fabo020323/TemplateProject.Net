using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;

namespace DConceptos_APK.Domain.Events.User
{
    /// <summary>
    /// Evento publicado cuando un nuevo usuario se registra en el sistema.
    /// </summary>
    public class UserCreatedEvent : IDomainEvent
    {
        public Guid UserId { get; }
        public string Email { get; }
        public RolUser Rol { get; }
        public DateTime OccurredOn { get; }

        public UserCreatedEvent(Guid id, string email, RolUser rol)
        {
            UserId = id;
            Email = email;
            Rol = rol;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
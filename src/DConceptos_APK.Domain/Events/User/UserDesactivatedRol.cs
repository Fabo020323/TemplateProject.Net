using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.User
{
    /// <summary>
    /// Evento publicado cuando un usuario es desactivado.
    /// </summary>
    public class UserDesactivatedRol : IDomainEvent
    {
        public Guid UserId { get; }
        public string Email { get; }
        public DateTime OccurredOn { get; }

        public UserDesactivatedRol(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
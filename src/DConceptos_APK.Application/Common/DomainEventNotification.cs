//Wrapper Pattern para INotification de MediatR, 
//para mantener el Domain independiente de MediatR (no usarlo en IDomainEvent)

using DConceptos_APK.Domain.Common;
using MediatR;

namespace DConceptos_APK.Application.Common;

/// <summary>
/// Wrapper que adapta IDomainEvent (Domain) a INotification (MediatR).
/// 
/// PROPÓSITO:
/// - Mantiene Domain puro sin dependencias de MediatR
/// - Permite que Infrastructure publique eventos usando MediatR
/// - Actúa como adaptador entre Domain e Infrastructure
/// 
/// PATRÓN: Adapter Pattern
/// 
/// USO:
/// - ApplicationDbContext envuelve cada IDomainEvent en este wrapper
/// - MediatR puede publicar el wrapper (que SÍ implementa INotification)
/// - Los handlers reciben DomainEventNotification<UserCreatedEvent>
/// </summary>
/// <typeparam name="TDomainEvent">Tipo del evento de dominio</typeparam>
public class DomainEventNotification<TDomainEvent> : INotification 
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }

    public DomainEventNotification(TDomainEvent domainEvent)
    {
        DomainEvent = domainEvent;
    }
}

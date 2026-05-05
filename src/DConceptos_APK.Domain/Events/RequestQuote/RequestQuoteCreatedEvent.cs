using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.RequestQuote;

/// <summary>
/// Evento publicado cuando se crea una nueva solicitud de cotización.
/// </summary>
public class RequestQuoteCreatedEvent : IDomainEvent
{
    public Guid RequestQuoteId { get; }
    public Guid UserId { get; }
    public double Price { get; }
    public DateTime OccurredOn { get; }

    public RequestQuoteCreatedEvent(Guid requestQuoteId, Guid userId, double price)
    {
        RequestQuoteId = requestQuoteId;
        UserId = userId;
        Price = price;
        OccurredOn = DateTime.UtcNow;
    }
}

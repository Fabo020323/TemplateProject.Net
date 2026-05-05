using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.RequestQuote;

/// <summary>
/// Evento publicado cuando una solicitud de cotización pasa a estado de revisión.
/// </summary>
public class RequestQuoteInReviewEvent : IDomainEvent
{
    public Guid RequestQuoteId { get; }
    public DateTime OccurredOn { get; }

    public RequestQuoteInReviewEvent(Guid requestQuoteId)
    {
        RequestQuoteId = requestQuoteId;
        OccurredOn = DateTime.UtcNow;
    }
}

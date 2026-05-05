using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.RequestQuote;

/// <summary>
/// Evento publicado cuando una solicitud de cotización es aprobada.
/// </summary>
public class RequestQuoteApprovedEvent : IDomainEvent
{
    public Guid RequestQuoteId { get; }
    public Guid UserId { get; }
    public double ApprovedPrice { get; }
    public DateTime OccurredOn { get; }

    public RequestQuoteApprovedEvent(Guid requestQuoteId, Guid userId, double approvedPrice)
    {
        RequestQuoteId = requestQuoteId;
        UserId = userId;
        ApprovedPrice = approvedPrice;
        OccurredOn = DateTime.UtcNow;
    }
}

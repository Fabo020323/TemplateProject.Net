using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.RequestQuote;

/// <summary>
/// Evento publicado cuando una solicitud de cotización es rechazada.
/// </summary>
public class RequestQuoteRejectedEvent : IDomainEvent
{
    public Guid RequestQuoteId { get; }
    public Guid UserId { get; }
    public string RejectionReason { get; }
    public DateTime OccurredOn { get; }

    public RequestQuoteRejectedEvent(Guid requestQuoteId, Guid userId, string rejectionReason)
    {
        RequestQuoteId = requestQuoteId;
        UserId = userId;
        RejectionReason = rejectionReason;
        OccurredOn = DateTime.UtcNow;
    }
}

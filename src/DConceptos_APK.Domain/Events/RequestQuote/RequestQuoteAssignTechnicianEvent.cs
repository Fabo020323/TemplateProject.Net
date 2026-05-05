using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.RequestQuote;

/// <summary>
/// Evento publicado cuando se asigna un técnico a una solicitud de cotización.
/// </summary>
public class RequestQuoteAssignTechnicianEvent: IDomainEvent
{
    public Guid RequestQuoteId { get; }
    public string ReferenceNumber { get; }
    public Guid TechnicianId { get; }
    public string TechnicianEmail { get; }
    public string TechnicianName { get; }
    public Guid ClientId { get; }
    public string ClientEmail { get; }
    public string ClientName { get; }
    public DateTime OccurredOn { get; }
    
    public RequestQuoteAssignTechnicianEvent(
        Guid requestQuoteId,
        string referenceNumber,
        Guid technicianId,
        string technicianEmail,
        string technicianName,
        Guid clientId,
        string clientEmail,
        string clientName)
    {
        RequestQuoteId = requestQuoteId;
        ReferenceNumber = referenceNumber;
        TechnicianId = technicianId;
        TechnicianEmail = technicianEmail;
        TechnicianName = technicianName;
        ClientId = clientId;
        ClientEmail = clientEmail;
        ClientName = clientName;
        OccurredOn = DateTime.UtcNow;
    }
}
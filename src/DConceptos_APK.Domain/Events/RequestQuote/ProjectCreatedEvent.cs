using DConceptos_APK.Domain.Common;

namespace DConceptos_APK.Domain.Events.Project;

public class ProjectCreatedEvent : IDomainEvent
{
    public Guid ProjectId { get; }
    public Guid ClientId { get; }
    public DateTime OccurredOn { get; }

    public ProjectCreatedEvent(Guid projectId, Guid clientId)
    {
        ProjectId = projectId;
        ClientId = clientId;
        OccurredOn = DateTime.UtcNow;
    }
}
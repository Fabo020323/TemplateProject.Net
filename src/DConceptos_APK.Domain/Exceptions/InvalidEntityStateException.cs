
namespace DConceptos_APK.Domain.Exceptions
{
    public class InvalidEntityStateException : DomainException
{
    public Guid EntityId { get; }
    public string EntityType { get; }

    public InvalidEntityStateException(
        Guid entityId,
        string entityType,
        string errorCode,
        string message)
        : base(errorCode, message)
    {
        EntityId = entityId;
        EntityType = entityType;
    }
}
}
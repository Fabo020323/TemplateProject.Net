namespace DConceptos_APK.Domain.Common;


public abstract class AggregateRoot : BaseEntity
{
    /// <summary>
    /// Constructor protegido para raíces de agregado.
    /// </summary>
    protected AggregateRoot() : base()
    {
    }
}

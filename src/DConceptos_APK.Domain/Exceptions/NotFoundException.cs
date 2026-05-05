namespace DConceptos_APK.Domain.Exceptions
{
    public class NotFoundException : DomainException
{
    public NotFoundException(string errorCode, string message)
        : base(errorCode, message)
    {
    }

    public NotFoundException(string errorCode, string message, Exception innerException)
        : base(errorCode, message, innerException)
    {
    }
}
}
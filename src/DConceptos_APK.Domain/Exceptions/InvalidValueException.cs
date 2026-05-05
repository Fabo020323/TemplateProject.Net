namespace DConceptos_APK.Domain.Exceptions
{
    public class InvalidValueException : DomainException
{
    public InvalidValueException(string errorCode, string message)
        : base(errorCode, message)
    {
    }

    public InvalidValueException(string errorCode, string message, Exception innerException)
        : base(errorCode, message, innerException)
    {
    }
}
}
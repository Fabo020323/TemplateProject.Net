namespace DConceptos_APK.Domain.Exceptions
{
    public class BusinessRuleViolationException : DomainException
    {
        public BusinessRuleViolationException(string errorCode, string message) : base(errorCode, message)
        {
        }

        public BusinessRuleViolationException(string errorCode, string message, Exception innerException) : base(errorCode, message, innerException)
        {
        }
    }
}
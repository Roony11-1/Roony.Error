namespace Roony.Error.Core.Exceptions;

public class AccessDeniedException : AppException
{
    public AccessDeniedException(string defaultMessage)
        : base("ERR-0003", defaultMessage, StandardErrorCategories.AccessDenied) { }

    public AccessDeniedException(string defaultMessage, string customMessage)
        : base("ERR-0003", defaultMessage, StandardErrorCategories.AccessDenied, customMessage) { }
}
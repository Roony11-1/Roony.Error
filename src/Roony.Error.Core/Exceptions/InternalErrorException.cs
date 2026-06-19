namespace Roony.Error.Core.Exceptions;

public class InternalErrorException : AppException
{
    public InternalErrorException(string defaultMessage)
        : base("ERR-0005", defaultMessage, StandardErrorCategories.InternalError) { }

    public InternalErrorException(string defaultMessage, Exception inner)
        : base("ERR-0005", defaultMessage, StandardErrorCategories.InternalError, inner) { }
}
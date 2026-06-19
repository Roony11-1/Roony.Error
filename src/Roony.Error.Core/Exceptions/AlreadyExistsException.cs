namespace Roony.Error.Core.Exceptions;

public class AlreadyExistsException : AppException
{
    public AlreadyExistsException(string defaultMessage)
        : base("ERR-0002", defaultMessage, StandardErrorCategories.AlreadyExists) { }

    public AlreadyExistsException(string defaultMessage, string customMessage)
        : base("ERR-0002", defaultMessage, StandardErrorCategories.AlreadyExists, customMessage) { }
}
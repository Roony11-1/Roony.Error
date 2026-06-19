namespace Roony.Error.Core.Exceptions;

public class InvalidInputException : AppException
{
    public InvalidInputException(string defaultMessage)
        : base("ERR-0004", defaultMessage, StandardErrorCategories.InvalidInput) { }

    public InvalidInputException(string defaultMessage, string customMessage)
        : base("ERR-0004", defaultMessage, StandardErrorCategories.InvalidInput, customMessage) { }

    public InvalidInputException(string defaultMessage, Exception inner)
        : base("ERR-0004", defaultMessage, StandardErrorCategories.InvalidInput, inner) { }
}
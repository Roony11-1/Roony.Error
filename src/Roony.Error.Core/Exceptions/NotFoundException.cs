namespace Roony.Error.Core.Exceptions;

/// <summary>
/// Excepción para recursos no encontrados.
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string defaultMessage)
        : base("ERR-0001", defaultMessage, StandardErrorCategories.NotFound) { }

    public NotFoundException(string defaultMessage, string customMessage)
        : base("ERR-0001", defaultMessage, StandardErrorCategories.NotFound, customMessage) { }

    public NotFoundException(string defaultMessage, Exception inner)
        : base("ERR-0001", defaultMessage, StandardErrorCategories.NotFound, inner) { }
}
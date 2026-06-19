namespace Roony.Error.Core.Exceptions;

/// <summary>
/// Excepción base abstracta para todas las excepciones de aplicación.
/// </summary>
public abstract class AppException : Exception
{
    public string Code { get; }
    public string DefaultMessage { get; }
    public ErrorCategory Category { get; }

    protected AppException(string code, string defaultMessage, ErrorCategory category)
        : base(defaultMessage)
    {
        Code = code;
        DefaultMessage = defaultMessage;
        Category = category;
    }

    protected AppException(string code, string defaultMessage, ErrorCategory category, string customMessage)
        : base(customMessage)
    {
        Code = code;
        DefaultMessage = defaultMessage;
        Category = category;
    }

    protected AppException(string code, string defaultMessage, ErrorCategory category, Exception inner)
        : base(defaultMessage, inner)
    {
        Code = code;
        DefaultMessage = defaultMessage;
        Category = category;
    }

    protected AppException(string code, string defaultMessage, ErrorCategory category, string customMessage, Exception inner)
        : base(customMessage, inner)
    {
        Code = code;
        DefaultMessage = defaultMessage;
        Category = category;
    }

    /// <summary>
    /// Mensaje para mostrar al cliente (puede ser el customMessage o defaultMessage)
    /// </summary>
    public string DisplayMessage => Message;
}
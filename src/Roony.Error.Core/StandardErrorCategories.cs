namespace Roony.Error.Core;

/// <summary>
/// Categorías de error estándar.
/// </summary>
public static class StandardErrorCategories
{
    public static readonly ErrorCategory NotFound = new("NOT_FOUND", "Recurso no encontrado");
    public static readonly ErrorCategory AlreadyExists = new("ALREADY_EXISTS", "El recurso ya existe");
    public static readonly ErrorCategory InvalidInput = new("INVALID_INPUT", "Entrada inválida");
    public static readonly ErrorCategory InternalError = new("INTERNAL_ERROR", "Error interno");
    public static readonly ErrorCategory AccessDenied = new("ACCESS_DENIED", "Acceso denegado");
    public static readonly ErrorCategory ServiceUnavailable = new("SERVICE_UNAVAILABLE", "Servicio no disponible");
}
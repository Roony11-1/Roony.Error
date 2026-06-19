using System.Collections.Concurrent;
using Roony.Error.Core;

namespace Roony.Error.Rest;

/// <summary>
/// Registro de mapeo entre categorías de error y códigos HTTP.
/// </summary>
public static class HttpStatusRegistry
{
    private static readonly ConcurrentDictionary<string, int> StatusMap = new();

    static HttpStatusRegistry()
    {
        StatusMap[StandardErrorCategories.NotFound.Name] = 404;
        StatusMap[StandardErrorCategories.AlreadyExists.Name] = 409;
        StatusMap[StandardErrorCategories.InvalidInput.Name] = 400;
        StatusMap[StandardErrorCategories.AccessDenied.Name] = 401;
        StatusMap[StandardErrorCategories.InternalError.Name] = 500;
        StatusMap[StandardErrorCategories.ServiceUnavailable.Name] = 503;
    }

    /// <summary>
    /// Registra una categoría de error personalizada con su código HTTP.
    /// </summary>
    public static void Register(ErrorCategory category, int httpStatus)
    {
        StatusMap[category.Name] = httpStatus;
    }

    /// <summary>
    /// Obtiene el código HTTP correspondiente a una categoría de error.
    /// </summary>
    public static int GetStatus(ErrorCategory category)
    {
        return StatusMap.GetValueOrDefault(category.Name, 500);
    }
}
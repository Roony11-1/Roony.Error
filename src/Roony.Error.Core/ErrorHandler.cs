using Microsoft.Extensions.Logging;
using Roony.Error.Core.Exceptions;

namespace Roony.Error.Core;

/// <summary>
/// Manejador central de errores.
/// Equivalente a io.github.roony11_1.error.core.ErrorHandler
/// </summary>
public static class ErrorHandler
{
    private static readonly ILogger? _logger;
    private static readonly bool _isDevelopment;

    static ErrorHandler()
    {
        _isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        
        try
        {
            using var loggerFactory = LoggerFactory.Create(builder => 
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Warning);
            });
            
            _logger = loggerFactory.CreateLogger(typeof(ErrorHandler));
        }
        catch
        {
            // Sin logging si falla
        }
    }

    /// <summary>
    /// Convierte cualquier excepción en un ErrorResponse.
    /// </summary>
    public static ErrorResponse ToErrorResponse(Exception exception)
    {
        if (exception is AppException appEx)
            return BuildFromAppException(appEx);

        return BuildFromUnexpected(exception);
    }

    private static ErrorResponse BuildFromAppException(AppException ex)
    {
        var response = new ErrorResponse(ex.Code, ex.DisplayMessage);
        EnrichWithDevelopmentDetails(response, ex);
        
        _logger?.LogWarning("AppException: {Code} - {Message}", ex.Code, ex.DisplayMessage);
        
        return response;
    }

    private static ErrorResponse BuildFromUnexpected(Exception ex)
    {
        var response = new ErrorResponse("ERR-0005", "Error interno inesperado");
        EnrichWithDevelopmentDetails(response, ex);
        
        _logger?.LogError(ex, "Error inesperado");
        
        return response;
    }

    private static void EnrichWithDevelopmentDetails(ErrorResponse response, Exception ex)
    {
        if (_isDevelopment)
        {
            response.Details ??= [];
            response.Details.Add(ex.ToString());
        }
    }
}
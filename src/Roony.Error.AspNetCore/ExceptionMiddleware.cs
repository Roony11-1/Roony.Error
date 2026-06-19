using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Roony.Error.Core;
using Roony.Error.Core.Exceptions;
using Roony.Error.Rest;

namespace Roony.Error.AspNetCore;

/// <summary>
/// Middleware global para manejo de excepciones.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (ex is AppException appEx)
            {
                _logger.LogWarning("AppException: {Code} - {Message}", 
                    appEx.Code, appEx.DisplayMessage);
            }
            else
            {
                _logger.LogError(ex, "Error inesperado. Path: {Path}", context.Request.Path);
            }
            
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = ErrorHandler.ToErrorResponse(exception);
        
        response.Path = context.Request.Path;
        response.TraceId = Activity.Current?.Id ?? context.TraceIdentifier;

        var statusCode = exception is AppException appEx
            ? HttpStatusRegistry.GetStatus(appEx.Category)
            : 500;

        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(response, JsonOptions);
        await context.Response.WriteAsync(json);
    }
}
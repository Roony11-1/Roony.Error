using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Roony.Error.AspNetCore;

/// <summary>
/// Extensiones para configurar los servicios de Roony.Error.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Agrega los servicios necesarios para el manejo de errores.
    /// </summary>
    public static IServiceCollection AddRoonyError(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        return services;
    }

    /// <summary>
    /// Agrega el middleware de manejo de excepciones.
    /// </summary>
    public static IApplicationBuilder UseRoonyError(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionMiddleware>();
    }

    /// <summary>
    /// Agrega el filtro de validación global a MVC.
    /// </summary>
    public static IMvcBuilder AddRoonyValidation(this IMvcBuilder builder)
    {
        return builder.AddMvcOptions(options => 
        {
            options.Filters.Add<ValidationFilter>();
        });
    }
}
using Microsoft.AspNetCore.Mvc.Filters;
using Roony.Error.Core.Exceptions;

namespace Roony.Error.AspNetCore;

/// <summary>
/// Filtro de validación para ModelState.
/// </summary>
public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value!.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x => $"{e.Key}: {x.ErrorMessage}"))
                .ToList();

            var details = string.Join("; ", errors);
            throw new InvalidInputException($"Datos inválidos: {details}");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
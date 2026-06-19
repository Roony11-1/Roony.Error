# Roony.Error - Sistema de Manejo de Errores para .NET

Librería modular para manejo consistente de errores en microservicios .NET.

## Paquetes

| Paquete | Descripción |
|---------|-------------|
| `Roony.Error.Core` | Excepciones base, ErrorResponse, ErrorHandler |
| `Roony.Error.Rest` | Mapeo de categorías de error a HTTP Status |
| `Roony.Error.AspNetCore` | Middleware, filtros y extensiones para ASP.NET Core |

## Instalación

```bash
dotnet add package Roony.Error.AspNetCore
```

## Uso

// Program.cs
```C#
using Roony.Error.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRoonyError();
builder.Services.AddControllers()
    .AddRoonyValidation();

var app = builder.Build();
app.UseRoonyError();
app.Run();
```

# Crear excepciones personalizadas

```C#
using Roony.Error.Core.Exceptions;

public class MascotaNotFoundException(long id) 
    : NotFoundException($"Mascota {id} no encontrada.");

public class OperacionInvalidaException(string motivo) 
    : InvalidInputException($"Operación inválida: {motivo}");
```
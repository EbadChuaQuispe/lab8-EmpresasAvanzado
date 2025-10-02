using Microsoft.AspNetCore.Mvc.Controllers;
using Newtonsoft.Json;
using System.Text;
using System.Reflection;

namespace Lab07_EbadChuaQuispe.Middleware;

public class ParameterValidationMiddleware
{
     private readonly RequestDelegate _next;

    public ParameterValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Solo aplica a solicitudes que tienen cuerpo de datos
        if (context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put)
        {
            // Habilita la relectura del cuerpo de la solicitud
            context.Request.EnableBuffering();
            
            var model = await DeserializeRequestBody(context);
            
            if (model == null)
            {
                context.Response.StatusCode = 400; // Bad Request
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("Cuerpo de la solicitud inválido, vacío o JSON mal formado.");
                return;
            }

            var validationErrors = ValidateModel(model);

            if (validationErrors.Any())
            {
                // Corta el pipeline y devuelve los errores de validación
                context.Response.StatusCode = 400; // Bad Request
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("Errores de Validación:\n" + string.Join("\n", validationErrors));
                return;
            }

            // 2. Si la validación pasa, restablece la posición del stream
            // para que el controlador pueda leer el cuerpo normalmente.
            context.Request.Body.Seek(0, SeekOrigin.Begin);
        }

        // Continúa con el siguiente middleware (o el controller)
        await _next(context);
    }

    private async Task<object?> DeserializeRequestBody(HttpContext context)
    {
        // ... (Tu implementación original con ligeras correcciones para robustez)
        var contentType = context.Request.ContentType;
        if (contentType != null && contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            // Intenta obtener el DTO que espera el método del Controller
            var actionDescriptor = context.GetEndpoint()?.Metadata.OfType<ControllerActionDescriptor>().FirstOrDefault();
            var dtoType = actionDescriptor?.MethodInfo.GetParameters()
                .Where(p => p.ParameterType.IsClass && p.ParameterType != typeof(string))
                .FirstOrDefault()?.ParameterType;

            if (dtoType != null)
            {
                // Leer el cuerpo desde el buffer
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                
                if (string.IsNullOrWhiteSpace(body)) return null;

                try
                {
                    return JsonConvert.DeserializeObject(body, dtoType);
                }
                catch { return null; } // Error de deserialización (JSON no coincide)
            }
        }
        return null;
    }

    private List<string> ValidateModel(object model)
    {
        var errors = new List<string>();
        // Validación de campos obligatorios (null)
        var properties = model.GetType().GetProperties();
        foreach (var property in properties)
        {
            var value = property.GetValue(model);
            if (value == null)
            {
                errors.Add($"El parámetro '{property.Name}' es obligatorio.");
            }
        }
        return errors;
    }
}
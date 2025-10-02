
using Newtonsoft.Json;

namespace Lab07_EbadChuaQuispe.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); 
            }
            catch (Exception ex)
            {
                // Llama al método para manejar la excepción y construir la respuesta.
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Establece el código de estado HTTP a 500 (Error Interno del Servidor)
            context.Response.StatusCode = 500; 
            context.Response.ContentType = "application/json";

            // Crea un objeto de respuesta con formato JSON
            var errorResponse = new 
            { 
                message = "Ocurrió un error interno del servidor.", 
                details = exception.Message 
                // Nota: En producción, es mejor NO exponer ex.Message por seguridad.
            };

            // Serializa el objeto a JSON y lo escribe en el cuerpo de la respuesta.
            return context.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
        }
    }
}
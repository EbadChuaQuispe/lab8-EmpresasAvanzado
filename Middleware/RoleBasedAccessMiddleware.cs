using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Lab07_EbadChuaQuispe.Middleware
{
    public class RoleBasedAccessMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleBasedAccessMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var userRole = context.User?.Claims?.FirstOrDefault(c => c.Type == "role")?.Value;
            
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                // Si falla la validación, detiene el pipeline.
                context.Response.StatusCode = 403; // Código 403 Forbidden (Prohibido)
                context.Response.ContentType = "text/plain"; // Tipo de contenido
                await context.Response.WriteAsync("Acceso denegado. El rol del usuario no tiene permisos.");
                return;
            }

            // Si el rol es "Admin", pasa la solicitud al siguiente middleware.
            await _next(context); 
        }
    }
}
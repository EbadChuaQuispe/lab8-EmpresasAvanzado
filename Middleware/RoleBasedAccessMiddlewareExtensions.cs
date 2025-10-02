namespace Microsoft.AspNetCore.Builder
{
    public static class RoleBasedAccessMiddlewareExtensions
    {
        public static IApplicationBuilder UseRoleBasedAccess(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<Lab07_EbadChuaQuispe.Middleware.RoleBasedAccessMiddleware>();
        }
    }
}
namespace Yerbowo.Api.Extensions.ApplicationBuilderExtensions;

public static class SecurityHeadersExtensions
{
    public static void UseSecurityHeaders(this IApplicationBuilder app)
    {
        app.UseHsts();

        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
            context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin-allow-popups";

            await next();
        });
    }
}

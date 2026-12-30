using Microsoft.AspNetCore.Http;
using OnlyMall.Application.JavaCompat.Security.security.component;

namespace OnlyMall.Admin.Api;

public sealed class AdminSecurityMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, JwtAuthenticationTokenFilter jwtFilter,
        DynamicAuthorizationManager authorizationManager,
        RestAuthenticationEntryPoint authenticationEntryPoint, RestfulAccessDeniedHandler accessDeniedHandler)
    {
        return jwtFilter.doFilterInternal(context.Request, context.Response, async request =>
        {
            if (authorizationManager.check(() => request.User, request))
            {
                await next(request);
                return;
            }

            if (request.User.Identity?.IsAuthenticated != true)
                await authenticationEntryPoint.commence(request.Request, request.Response, "Full authentication is required to access this resource");
            else
                await accessDeniedHandler.handle(request.Request, request.Response, "Access Denied");
        });
    }
}

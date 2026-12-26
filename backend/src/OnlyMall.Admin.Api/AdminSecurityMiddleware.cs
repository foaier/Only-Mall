using Microsoft.AspNetCore.Http;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Application.JavaCompat.Security.security.component;

namespace OnlyMall.Admin.Api;

public sealed class AdminSecurityMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, JwtAuthenticationTokenFilter jwtFilter,
        DynamicAuthorizationManager authorizationManager, UmsAdminService adminService,
        RestAuthenticationEntryPoint authenticationEntryPoint, RestfulAccessDeniedHandler accessDeniedHandler)
    {
        return jwtFilter.doFilterInternal(context, async request =>
        {
            if (authorizationManager.check(() => request.User, request))
            {
                await next(request);
                return;
            }

            if (request.User.Identity?.IsAuthenticated != true)
                await authenticationEntryPoint.commence(request, "Full authentication is required to access this resource");
            else
                await accessDeniedHandler.handle(request, "Access Denied");
        });
    }
}

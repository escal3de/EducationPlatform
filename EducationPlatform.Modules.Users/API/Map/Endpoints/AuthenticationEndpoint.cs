using System.Security.Claims;
using EducationPlatform.Modules.Users.API.Map.Extensions;
using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using EducationPlatform.Modules.Users.Application.Handlers.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EducationPlatform.Modules.Users.API.Map.Endpoints;

public static class AuthenticationEndpoint
{
    public static RouteGroupBuilder MapAuthenticationEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/register",
            async (RegisterUserHandler handler, RegisterUserRequest request,
                    CancellationToken cancellationToken = default)
                => Results.Ok(await handler.HandleAsync(request, cancellationToken)));

        group.MapPost("/login",
            async (HttpContext context, LoginUserHandler handler, LoginUserRequest request,
                CancellationToken cancellationToken = default) =>
            {
                var handle = await handler.HandleAsync(request, cancellationToken);

                context.Response.Cookies.Append("accessToken", handle.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = context.Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddHours(12),
                    Path = "/"
                });

                return Results.Ok(handle);
            });

        group.MapGet("/me",
            async (ClaimsPrincipal user, GetMeHandler handler, CancellationToken cancellationToken = default) =>
            {
                var userId = user.GetRequiredUserId();
                return Results.Ok(await handler.HandleAsync(userId.Value, cancellationToken));
            }).RequireAuthorization();
        
        return group;
    }
}
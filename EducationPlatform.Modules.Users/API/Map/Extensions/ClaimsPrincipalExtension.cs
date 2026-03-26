using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EducationPlatform.Modules.Users.API.Map.Extensions;

public static class ClaimsPrincipalExtension
{
    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirst(JwtRegisteredClaimNames.Sub)
                    ?? user.FindFirst(ClaimTypes.NameIdentifier);

        return Guid.TryParse(value.Value, out var userId) ? userId : null;
    }

    public static Guid? GetRequiredUserId(this ClaimsPrincipal user)
    {
        var userId = user.GetUserId();

        if (userId is null)
            throw new UnauthorizedAccessException("User id claim is missing or invalid");
        
        return userId.Value;
    }
}
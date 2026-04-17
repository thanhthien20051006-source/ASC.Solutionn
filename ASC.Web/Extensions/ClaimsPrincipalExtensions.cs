using System.Security.Claims;
using ASC.Web.Models;

namespace ASC.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal? principal)
    {
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return new CurrentUser { IsAuthenticated = false };
        }

        var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return new CurrentUser
        {
            IsAuthenticated = true,
            UserId = principal.FindFirstValue(ClaimTypes.NameIdentifier),
            UserName = principal.Identity?.Name ?? principal.FindFirstValue(ClaimTypes.Name),
            Email = principal.FindFirstValue(ClaimTypes.Email),
            Roles = roles
        };
    }
}

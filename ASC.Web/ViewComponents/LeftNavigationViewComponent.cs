using ASC.Web.Data.Interfaces;
using ASC.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASC.Web.ViewComponents;

public class LeftNavigationViewComponent : ViewComponent
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly INavigationCacheOperations _navigationCacheOperations;

    public LeftNavigationViewComponent(
        UserManager<IdentityUser> userManager,
        INavigationCacheOperations navigationCacheOperations)
    {
        _userManager = userManager;
        _navigationCacheOperations = navigationCacheOperations;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var roles = new List<string>();

        if (User?.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user is not null)
            {
                roles = (await _userManager.GetRolesAsync(user)).ToList();
            }
        }

        var model = await _navigationCacheOperations.GetMenuForRolesAsync(roles);
        return View(model);
    }
}

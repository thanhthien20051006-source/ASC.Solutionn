using ASC.Web.Models;

namespace ASC.Web.Data.Interfaces;

public interface INavigationCacheOperations
{
    Task<IList<NavigationMenuItem>> GetMenuForRolesAsync(IEnumerable<string> roles);
    Task PreloadAsync();
}

using ASC.Web.Data.Interfaces;
using ASC.Web.Models;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace ASC.Web.Data;

public class NavigationCacheOperations : INavigationCacheOperations
{
    private const string CacheKey = "navigation:root";
    private readonly IMemoryCache _memoryCache;
    private readonly IWebHostEnvironment _environment;

    public NavigationCacheOperations(IMemoryCache memoryCache, IWebHostEnvironment environment)
    {
        _memoryCache = memoryCache;
        _environment = environment;
    }

    public async Task<IList<NavigationMenuItem>> GetMenuForRolesAsync(IEnumerable<string> roles)
    {
        var root = await GetNavigationRootAsync();
        var roleSet = roles?.ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var filtered = FilterByRoles(root.MenuItems, roleSet)
            .OrderBy(i => i.Sequence)
            .ToList();

        return filtered;
    }

    public async Task PreloadAsync()
    {
        _ = await GetNavigationRootAsync();
    }

    private async Task<NavigationRoot> GetNavigationRootAsync()
    {
        if (_memoryCache.TryGetValue(CacheKey, out NavigationRoot? cached) && cached is not null)
        {
            return cached;
        }

        var navPath = Path.Combine(_environment.ContentRootPath, "Navigation.json");
        if (!File.Exists(navPath))
        {
            return new NavigationRoot();
        }

        var json = await File.ReadAllTextAsync(navPath);
        var root = JsonConvert.DeserializeObject<NavigationRoot>(json) ?? new NavigationRoot();

        _memoryCache.Set(CacheKey, root, TimeSpan.FromMinutes(30));
        return root;
    }

    private static IEnumerable<NavigationMenuItem> FilterByRoles(IEnumerable<NavigationMenuItem> items, HashSet<string> roles)
    {
        foreach (var item in items)
        {
            var isAllowed = item.UserRoles.Count == 0 || item.UserRoles.Any(r => roles.Contains(r));
            if (!isAllowed)
            {
                continue;
            }

            var clone = new NavigationMenuItem
            {
                DisplayName = item.DisplayName,
                MaterialIcon = item.MaterialIcon,
                Link = item.Link,
                IsNested = item.IsNested,
                Sequence = item.Sequence,
                UserRoles = item.UserRoles.ToList(),
                NestedItems = FilterByRoles(item.NestedItems, roles).OrderBy(i => i.Sequence).ToList()
            };

            yield return clone;
        }
    }
}

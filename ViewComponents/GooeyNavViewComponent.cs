using MediConnect.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.ViewComponents;

public class GooeyNavViewModel
{
    public IReadOnlyList<NavItem> Items { get; init; } = Array.Empty<NavItem>();
    public int ActiveIndex { get; init; } = 0;
}

public class GooeyNavViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(IEnumerable<NavItem>? items = null, int? initialActiveIndex = null)
    {
        var list = (items ?? Array.Empty<NavItem>()).ToList();
        var activeIndex = initialActiveIndex ?? ResolveActiveIndex(list);

        return View(new GooeyNavViewModel
        {
            Items = list,
            ActiveIndex = activeIndex
        });
    }

    private int ResolveActiveIndex(List<NavItem> items)
    {
        if (items.Count == 0) return -1;

        var currentPath = ViewContext.HttpContext.Request.Path.Value ?? "/";

        for (var i = 0; i < items.Count; i++)
        {
            var href = items[i].Href;
            if (string.IsNullOrEmpty(href)) continue;

            if (href == "/")
            {
                if (string.Equals(currentPath, "/", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(currentPath, "/Home", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(currentPath, "/Home/Index", StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            else if (currentPath.StartsWith(href, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }
}

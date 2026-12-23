using Microsoft.AspNetCore.Components.Routing;

namespace Phydelta.Ph4Blazor;

/// <summary>URL comparison of <c>NavItem.Match</c> and of the menu (<see cref="NavMenu.FindActivePath"/>).</summary>
internal static class UrlMatcher
{
    /// <summary>The URL without query, fragment, or trailing slash.</summary>
    public static string PathOf(string uri)
    {
        var end = uri.IndexOfAny(['?', '#']);
        return (end < 0 ? uri : uri[..end]).TrimEnd('/');
    }

    /// <summary>
    /// Whether the current path matches the target one (both already passed through <see cref="PathOf"/>), ignoring
    /// case: equal or, with <see cref="NavLinkMatch.Prefix"/>, starts with it followed by <c>/</c>.
    /// </summary>
    public static bool Matches(string currentPath, string targetPath, NavLinkMatch match) =>
        string.Equals(currentPath, targetPath, StringComparison.OrdinalIgnoreCase)
        || (match == NavLinkMatch.Prefix
            && currentPath.StartsWith(targetPath + "/", StringComparison.OrdinalIgnoreCase));
}

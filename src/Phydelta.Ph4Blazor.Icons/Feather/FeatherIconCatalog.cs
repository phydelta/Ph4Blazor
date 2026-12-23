using System.Diagnostics.CodeAnalysis;

namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// List of all the icons in <see cref="FeatherIcons"/> with their name and search tags, for
/// search boxes, selectors, or icons whose name arrives at run time.
/// </summary>
/// <remarks>
/// It is separate from <see cref="FeatherIcons"/> on purpose: it is the only type that references all the
/// icons. If the application does not use it, the trimmer (WebAssembly) removes it along with the icons that are not
/// used directly; if the application uses it, all 287 are kept.
/// </remarks>
public static partial class FeatherIconCatalog
{
    private static Dictionary<string, IconCatalogEntry>? s_porNombre;

    /// <summary>All icons, sorted by name. They are created the first time they are read.</summary>
    public static IReadOnlyList<IconCatalogEntry> All => field ??= CreateEntries();

    /// <summary>Finds an icon by its Feather name (<c>"arrow-down-circle"</c>).</summary>
    /// <param name="name">Lowercase name with hyphens, as in <c>data-feather</c>.</param>
    /// <param name="icon">The icon, if it exists.</param>
    public static bool TryGet(string name, [NotNullWhen(true)] out SvgIconSource? icon)
    {
        ArgumentNullException.ThrowIfNull(name);
        s_porNombre ??= All.ToDictionary(e => e.Name, StringComparer.Ordinal);
        icon = s_porNombre.TryGetValue(name, out var entrada) ? (SvgIconSource)entrada.Source : null;
        return icon is not null;
    }

    /// <summary>
    /// Filters the icons whose name or any tag contains <paramref name="text"/> (case-insensitive).
    /// With empty text it returns all of them.
    /// </summary>
    public static IEnumerable<IconCatalogEntry> Search(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return All;
        }

        var buscado = text.Trim();
        return All.Where(e => e.Name.Contains(buscado, StringComparison.OrdinalIgnoreCase)
            || e.Tags.Any(t => t.Contains(buscado, StringComparison.OrdinalIgnoreCase)));
    }
}

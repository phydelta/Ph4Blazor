namespace Phydelta.Ph4Blazor.Icons;

// Hand-written part of FeatherIcons; the icons are in FeatherIcons.g.cs (scripts/actualizar-iconos.mjs).
public static partial class FeatherIcons
{
    // Attributes that feather.replace() sets on all icons (dist/feather.js, defaultAttrs).
    private static readonly IReadOnlyDictionary<string, object> SvgAttributes = new Dictionary<string, object>(StringComparer.Ordinal)
    {
        ["fill"] = "none",
        ["stroke"] = "currentColor",
        ["stroke-width"] = "2",
        ["stroke-linecap"] = "round",
        ["stroke-linejoin"] = "round",
    };

    // A single shared method: the SVG literal stays in the getter of each icon, not here.
    private static SvgIconSource Create(string name, string content) =>
        new(content, SvgIconSource.DefaultViewBox, $"feather feather-{name}", SvgAttributes);
}

namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// Icons from <see href="https://iconscout.com/unicons">Unicons</see> (<i>line</i> style) through CSS classes:
/// <c>uil uil-{name}</c>. The package does <b>not</b> include its CSS or its fonts: the application loads them, for
/// example from the Iconscout CDN (<see cref="CdnStylesheet"/>).
/// </summary>
/// <remarks>
/// Usage: <c>&lt;Icon Source='@UniconsIcons.Line("bell")' /&gt;</c>. Check the Unicons
/// (Iconscout) license before using them in your application.
/// </remarks>
public static class UniconsIcons
{
    /// <summary>
    /// Style sheet of Unicons <i>line</i> on the Iconscout CDN, pinned version
    /// (<c>&lt;link rel="stylesheet" href="@UniconsIcons.CdnStylesheet" /&gt;</c>).
    /// </summary>
    public const string CdnStylesheet = "https://unicons.iconscout.com/release/v4.0.8/css/line.css";

    /// <summary>Icon of the <i>line</i> style: <c>uil uil-{name}</c>.</summary>
    /// <param name="name">Icon name (<c>"bell"</c> or <c>"uil-bell"</c>).</param>
    public static CssIconSource Line(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var nombre = name.Trim();
        return new CssIconSource(nombre.StartsWith("uil-", StringComparison.Ordinal)
            ? $"uil {nombre}"
            : $"uil uil-{nombre}");
    }
}

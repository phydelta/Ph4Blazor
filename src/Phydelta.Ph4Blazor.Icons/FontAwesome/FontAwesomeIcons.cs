namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// Icons from <see href="https://fontawesome.com">FontAwesome Free</see> through CSS classes (webfont, without the
/// <c>all.min.js</c> that replaces the <c>&lt;i&gt;</c> with <c>&lt;svg&gt;</c> and breaks Blazor's diffing).
/// </summary>
/// <remarks>
/// <para>Requires loading the style sheet included in the package:
/// <c>&lt;link rel="stylesheet" href="@Assets[FontAwesomeIcons.StylesheetPath]" /&gt;</c>.</para>
/// <para>Usage: <c>&lt;Icon Source='@FontAwesomeIcons.Solid("house")' /&gt;</c>. The name is the one on
/// <see href="https://fontawesome.com/search?ic=free">fontawesome.com</see>, with or without the prefix
/// <c>fa-</c>. Version 5 names (<c>fas fa-home</c>) still work: the
/// version 7 CSS includes the aliases.</para>
/// <para>FontAwesome Free licenses: icons CC BY 4.0, fonts SIL OFL 1.1, code MIT
/// (<c>wwwroot/fontawesome/LICENSE.txt</c>).</para>
/// </remarks>
public static class FontAwesomeIcons
{
    /// <summary>Path of the FontAwesome Free style sheet included in the package (with its webfonts).</summary>
    public const string StylesheetPath = "_content/Phydelta.Ph4Blazor.Icons/fontawesome/css/all.min.css";

    /// <summary>Icon of the solid style: <c>fa-solid fa-{name}</c>.</summary>
    /// <param name="name">Icon name (<c>"house"</c> or <c>"fa-house"</c>).</param>
    public static CssIconSource Solid(string name) => Create("fa-solid", name);

    /// <summary>Icon of the regular style (outline): <c>fa-regular fa-{name}</c>.</summary>
    /// <param name="name">Icon name (<c>"bell"</c> or <c>"fa-bell"</c>).</param>
    public static CssIconSource Regular(string name) => Create("fa-regular", name);

    /// <summary>Brand logo: <c>fa-brands fa-{name}</c>.</summary>
    /// <param name="name">Icon name (<c>"github"</c> or <c>"fa-github"</c>).</param>
    public static CssIconSource Brands(string name) => Create("fa-brands", name);

    private static CssIconSource Create(string style, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var nombre = name.Trim();
        return new CssIconSource(nombre.StartsWith("fa-", StringComparison.Ordinal)
            ? $"{style} {nombre}"
            : $"{style} fa-{nombre}");
    }
}

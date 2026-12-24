using System.Text;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Text format of <see cref="ThemeSettings"/> shared by <c>localStorage</c>, the cookie, and the startup script:
/// <c>key=value</c> pairs separated by <c>&amp;</c>, with the same keys and values as the
/// URL parameters of <see cref="ThemeControlParameter"/> (<c>color-scheme=dark&amp;navigation-type=combo…</c>).
/// </summary>
/// <remarks>
/// <para>No JSON or reflection: safe with trimming/AOT and readable with <c>URLSearchParams</c> in JavaScript.</para>
/// <para>Keys: <c>color-scheme</c> (<c>light</c>/<c>dark</c>/<c>auto</c>), <c>rtl</c> (<c>true</c>/<c>false</c>;
/// also via URL), <c>navigation-type</c>
/// (<c>vertical</c>/<c>horizontal</c>/<c>combo</c>/<c>dual-nav</c>), <c>vertical-navbar-appearance</c>, and
/// <c>horizontal-navbar-appearance</c> (<c>default</c>/<c>darker</c>), <c>horizontal-navbar-shape</c>
/// (<c>default</c>/<c>slim</c>), <c>navbar-vertical-collapsed</c> (<c>true</c>/<c>false</c>), and
/// <c>palette</c> and <c>typography</c> (<c>default</c> or the name of a <see cref="ThemeVariant"/>). Unknown keys and
/// invalid values are ignored.</para>
/// </remarks>
public static class ThemeSettingsSerializer
{
    /// <summary>
    /// URL parameter that enables configuration through the query string:
    /// <c>?theme-control=true&amp;color-scheme=dark</c> resets the default values and applies the ones given.
    /// </summary>
    public const string ThemeControlParameter = "theme-control";

    internal const string ColorSchemeKey = "color-scheme";
    internal const string RtlKey = "rtl";
    internal const string NavigationTypeKey = "navigation-type";
    internal const string VerticalAppearanceKey = "vertical-navbar-appearance";
    internal const string TopShapeKey = "horizontal-navbar-shape";
    internal const string TopAppearanceKey = "horizontal-navbar-appearance";
    internal const string CollapsedKey = "navbar-vertical-collapsed";
    internal const string PaletteKey = "palette";
    internal const string TypographyKey = "typography";

    /// <summary>Converts the configuration to text (all keys, in fixed order).</summary>
    internal static string Serialize(ThemeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new StringBuilder()
            .Append(ColorSchemeKey).Append('=').Append(ToToken(settings.ColorScheme))
            .Append('&').Append(RtlKey).Append('=').Append(ToToken(settings.IsRtl))
            .Append('&').Append(NavigationTypeKey).Append('=').Append(ToToken(settings.NavbarPosition))
            .Append('&').Append(VerticalAppearanceKey).Append('=').Append(ToToken(settings.NavbarVerticalStyle))
            .Append('&').Append(TopShapeKey).Append('=').Append(ToToken(settings.NavbarTopShape))
            .Append('&').Append(TopAppearanceKey).Append('=').Append(ToToken(settings.NavbarTopStyle))
            .Append('&').Append(CollapsedKey).Append('=').Append(ToToken(settings.IsNavbarVerticalCollapsed))
            .Append('&').Append(PaletteKey).Append('=').Append(ToToken(settings.Palette))
            .Append('&').Append(TypographyKey).Append('=').Append(ToToken(settings.Typography))
            .ToString();
    }

    /// <summary>
    /// Reads a saved configuration. It starts from <paramref name="defaults"/> and applies the recognized keys;
    /// if <paramref name="value"/> is null or empty, it returns <paramref name="defaults"/>. It accepts the value as is
    /// or URL-encoded (as it is stored in the cookie).
    /// </summary>
    internal static ThemeSettings Deserialize(string? value, ThemeSettings defaults)
    {
        ArgumentNullException.ThrowIfNull(defaults);
        if (string.IsNullOrWhiteSpace(value))
        {
            return defaults;
        }

        // The script writes the cookie with encodeURIComponent: if it arrives undecoded, it does not contain '='.
        if (!value.Contains('=', StringComparison.Ordinal))
        {
            value = Uri.UnescapeDataString(value);
        }

        var result = defaults;
        foreach (var (key, token) in Pairs(value))
        {
            result = Apply(result, key, token);
        }
        return result;
    }

    /// <summary>
    /// Interprets the query string of a URL in the style of <c>config.js</c>: if it contains
    /// <see cref="ThemeControlParameter"/>, it returns <paramref name="defaults"/> with the recognized parameters
    /// applied; otherwise, <see langword="null"/>.
    /// </summary>
    /// <param name="query">Query string, with or without the leading <c>?</c>.</param>
    /// <param name="defaults">Starting configuration.</param>
    internal static ThemeSettings? FromQuery(string? query, ThemeSettings defaults)
    {
        ArgumentNullException.ThrowIfNull(defaults);
        if (string.IsNullOrEmpty(query))
        {
            return null;
        }

        var pairs = Pairs(query.TrimStart('?')).ToList();
        if (!pairs.Exists(p => p.Key == ThemeControlParameter))
        {
            return null;
        }

        var result = defaults;
        foreach (var (key, token) in pairs)
        {
            result = Apply(result, key, token);
        }
        return result;
    }

    private static IEnumerable<KeyValuePair<string, string>> Pairs(string value)
    {
        foreach (var part in value.Split('&', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var igual = part.IndexOf('=', StringComparison.Ordinal);
            var key = igual < 0 ? part : part[..igual];
            var token = igual < 0 ? string.Empty : part[(igual + 1)..];
            yield return new(Unescape(key), Unescape(token));
        }
    }

    private static string Unescape(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));

    private static ThemeSettings Apply(ThemeSettings settings, string key, string token) => key switch
    {
        ColorSchemeKey when TryParseColorScheme(token, out var v) => settings with { ColorScheme = v },
        RtlKey when bool.TryParse(token, out var v) => settings with { IsRtl = v },
        NavigationTypeKey when TryParseNavbarPosition(token, out var v) => settings with { NavbarPosition = v },
        VerticalAppearanceKey when TryParseAppearance(token, out var v) => settings with { NavbarVerticalStyle = v },
        TopShapeKey when TryParseShape(token, out var v) => settings with { NavbarTopShape = v },
        TopAppearanceKey when TryParseAppearance(token, out var v) => settings with { NavbarTopStyle = v },
        CollapsedKey when bool.TryParse(token, out var v) => settings with { IsNavbarVerticalCollapsed = v },
        PaletteKey when TryParseVariant(token, out var v) => settings with { Palette = v },
        TypographyKey when TryParseVariant(token, out var v) => settings with { Typography = v },
        _ => settings,
    };

    internal static string ToToken(ColorScheme value) => value switch
    {
        ColorScheme.Dark => "dark",
        ColorScheme.Auto => "auto",
        _ => "light",
    };

    internal static string ToToken(bool value) => value ? "true" : "false";

    internal static string ToToken(NavbarPosition value) => value switch
    {
        NavbarPosition.Horizontal => "horizontal",
        NavbarPosition.Combo => "combo",
        NavbarPosition.Dual => "dual-nav",
        _ => "vertical",
    };

    internal static string ToToken(NavbarAppearance value) => value == NavbarAppearance.Darker ? "darker" : "default";

    internal static string ToToken(NavbarTopShape value) => value == NavbarTopShape.Slim ? "slim" : "default";

    internal static string ToToken(string? variant) =>
        variant is not null && ThemeVariant.IsValidName(variant) ? variant : ThemeVariant.DefaultName;

    // The name is not checked against the registered variants: with an unknown one the theme keeps its own look.
    private static bool TryParseVariant(string token, out string? value)
    {
        value = token == ThemeVariant.DefaultName ? null : token;
        return ThemeVariant.IsValidName(token);
    }

    private static bool TryParseColorScheme(string token, out ColorScheme value)
    {
        value = token.ToLowerInvariant() switch
        {
            "light" => ColorScheme.Light,
            "dark" => ColorScheme.Dark,
            "auto" => ColorScheme.Auto,
            _ => (ColorScheme)(-1),
        };
        return value >= 0;
    }

    private static bool TryParseNavbarPosition(string token, out NavbarPosition value)
    {
        value = token.ToLowerInvariant() switch
        {
            "vertical" => NavbarPosition.Vertical,
            "horizontal" => NavbarPosition.Horizontal,
            "combo" => NavbarPosition.Combo,
            "dual-nav" or "dual" => NavbarPosition.Dual,
            _ => (NavbarPosition)(-1),
        };
        return value >= 0;
    }

    private static bool TryParseAppearance(string token, out NavbarAppearance value)
    {
        value = token.ToLowerInvariant() switch
        {
            "default" => NavbarAppearance.Default,
            "darker" => NavbarAppearance.Darker,
            _ => (NavbarAppearance)(-1),
        };
        return value >= 0;
    }

    private static bool TryParseShape(string token, out NavbarTopShape value)
    {
        value = token.ToLowerInvariant() switch
        {
            "default" => NavbarTopShape.Default,
            "slim" => NavbarTopShape.Slim,
            _ => (NavbarTopShape)(-1),
        };
        return value >= 0;
    }
}

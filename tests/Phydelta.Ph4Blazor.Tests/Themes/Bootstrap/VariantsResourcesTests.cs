using System.Globalization;
using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

/// <summary>
/// Palettes and typographies of the Bootstrap theme (#14, ADR-023): tokens, contrast and coverage of the colors that Bootstrap
/// compiles into its component rules.
/// </summary>
public partial class VariantsResourcesTests
{
    private const string AssetsPrefix = "_content/Phydelta.Ph4Blazor.Themes.Bootstrap/";
    private const double MinimumTextContrast = 4.5; // WCAG 2.2 AA.
    private static readonly string Root = Path.Join(FindRoot(), "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot");
    private static readonly string[] States = ["primary", "secondary", "success", "info", "warning", "danger"];
    private static readonly string[] Colors = [.. States, "light", "dark"];

    public static TheoryData<string, bool> PalettesAndSchemes()
    {
        var data = new TheoryData<string, bool>();
        foreach (var palette in BootstrapPalettes.All)
        {
            data.Add(palette.Name, false);
            data.Add(palette.Name, true);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(PalettesAndSchemes))]
    public void Palette_Texts_HaveEnoughContrast(string name, bool dark)
    {
        var tokens = PaletteTokens(name, dark);
        var pairs = new List<(string Text, string Background)>
        {
            ("body-color", "body-bg"), ("body-color", "secondary-bg"), ("body-color", "tertiary-bg"),
            ("emphasis-color", "body-bg"), ("link-color", "body-bg"), ("link-hover-color", "body-bg"), ("code-color", "body-bg"),
        };
        foreach (var color in Colors)
        {
            pairs.Add(($"{color}-contrast", color));
            pairs.Add(($"{color}-contrast", $"{color}-hover"));
            pairs.Add(($"{color}-contrast", $"{color}-active"));
            pairs.Add(($"{color}-text-emphasis", $"{color}-bg-subtle"));
        }
        foreach (var state in States)
        {
            pairs.Add((state, "body-bg"));
            pairs.Add(("emphasis-color", $"{state}-bg-subtle"));
        }

        var failures = pairs
            .Select(p => (p.Text, p.Background, Ratio: Contrast(tokens[p.Text], tokens[p.Background])))
            .Where(p => p.Ratio < MinimumTextContrast)
            .Select(p => $"{p.Text} on {p.Background}: {p.Ratio:0.00}");

        Assert.Empty(failures);
    }

    [Theory]
    [MemberData(nameof(PalettesAndSchemes))]
    public void Palette_DefinesEveryTokenOfTheLayer(string name, bool dark)
    {
        var used = Token().Matches(Section("[data-p4b-palette]", "/* Typography */")).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        Assert.Empty(used.Except(PaletteTokens(name, dark).Keys));
    }

    [Theory]
    [MemberData(nameof(PalettesAndSchemes))]
    public void Palette_RgbTriplets_MatchTheirColor(string name, bool dark)
    {
        var tokens = PaletteTokens(name, dark);

        foreach (var (key, value) in tokens.Where(t => t.Key.EndsWith("-rgb", StringComparison.Ordinal)))
        {
            var color = tokens[key[..^4]];
            if (color.StartsWith('#'))
            {
                Assert.Equal(string.Join(", ", Rgb(color)), value);
            }
        }
    }

    [Theory]
    [InlineData(":root,\n[data-bs-theme=light] {", "[data-p4b-palette],")]
    [InlineData("\n[data-bs-theme=dark] {", ":where([data-p4b-palette])[data-bs-theme=\"dark\"],")]
    public void Layer_Fallbacks_AreTheValuesOfBootstrap(string bootstrapSelector, string layerSelector)
    {
        var layer = Block(Read("css", "ph4blazor-variants.css"), layerSelector);
        var bootstrap = Declarations(Block(Read("css", "bootstrap.css"), ":root,\n[data-bs-theme=light] {"));
        foreach (var (key, value) in Declarations(Block(Read("css", "bootstrap.css"), bootstrapSelector)))
        {
            bootstrap[key] = value;
        }

        var mapped = Declarations(layer);

        Assert.True(mapped.Count > 60);
        Assert.All(mapped, d => Assert.Equal($"var(--p4b-theme-{d.Key["--bs-".Length..]}, {bootstrap[d.Key]})", d.Value));
    }

    /// <summary>If an update of Bootstrap compiles a color into another rule, it has to be added to the layer.</summary>
    [Fact]
    public void Layer_CoversEveryColorThatBootstrapCompilesIntoARule()
    {
        var covered = Rules(Read("css", "ph4blazor-variants.css"))
            .SelectMany(r => r.Selectors.SelectMany(s => r.Declarations.Select(d => $"{Normalize(s)}|{d.Key}")))
            .ToHashSet(StringComparer.Ordinal);

        var missing = Rules(Read("css", "bootstrap.css"))
            .Where(r => !r.Selectors.Any(s => s is ":root" or "[data-bs-theme=light]" or "[data-bs-theme=dark]"))
            .SelectMany(r => r.Declarations.Where(d => HasHue(d.Value)).SelectMany(d => r.Selectors.Select(s => $"{Normalize(s)}|{d.Key}")))
            .Where(r => !covered.Contains(r))
            // Known exceptions: the validation icons keep their green and red, and dropdown-menu-dark is deprecated in
            // Bootstrap and not used by the components.
            .Where(r => !r.Contains("valid", StringComparison.Ordinal) && !r.StartsWith(".dropdown-menu-dark", StringComparison.Ordinal))
            .Distinct();

        Assert.Empty(missing);
    }

    /// <summary>The sheets that paint text on a theme color use the contrast of that same color.</summary>
    [Theory]
    [InlineData("Phydelta.Ph4Blazor.Themes.Bootstrap", "ph4blazor-compat.css")]
    [InlineData("Phydelta.Ph4Blazor.Integrations.Gantt", "gantt.css")]
    [InlineData("Phydelta.Ph4Blazor.Integrations.Calendar", "calendar.css")]
    [InlineData("Phydelta.Ph4Blazor.Integrations.Editor", "tinymce-skin.css")]
    public void Consumers_TextOnThemeColor_IsNotFixedWhite(string project, string file)
    {
        var css = Comment().Replace(File.ReadAllText(Path.Join(FindRoot(), "src", project, "wwwroot", "css", file)), "");

        var fixedWhite = Rules(css)
            .Where(r => r.Declarations.TryGetValue("color", out var color) && FixedWhite().IsMatch(color))
            .Where(r => r.Declarations.Any(d => d.Key.StartsWith("background", StringComparison.Ordinal) && ThemeColor().IsMatch(d.Value)))
            .Select(r => r.Selectors[0]);

        Assert.Empty(fixedWhite);
    }

    [Fact]
    public void Gantt_BarColors_UseTheirOwnContrast()
    {
        var css = File.ReadAllText(Path.Join(FindRoot(), "src", "Phydelta.Ph4Blazor.Integrations.Gantt", "wwwroot", "css", "gantt.css"));

        Assert.All(Colors, c => Assert.Contains(
            $"--dhx-gantt-task-color: var(--p4b-theme-{c}-contrast,", Block(css, $".p4b-gantt-task-{c} {{"), StringComparison.Ordinal));
    }

    [Fact]
    public void Layer_WithoutAttributes_DoesNotApply()
    {
        Assert.All(
            Rules(Read("css", "ph4blazor-variants.css")).SelectMany(r => r.Selectors),
            s => Assert.Contains("[data-p4b-", s, StringComparison.Ordinal));
    }

    [Fact]
    public void Variants_Stylesheets_ExistAndOnlyDeclareTokens()
    {
        var variants = BootstrapPalettes.All.Select(v => (Variant: v, Attribute: "data-p4b-palette"))
            .Concat(BootstrapTypographies.All.Select(v => (Variant: v, Attribute: "data-p4b-typography")));

        foreach (var (variant, attribute) in variants)
        {
            var css = Read(variant.Stylesheet![AssetsPrefix.Length..].Split('/'));
            foreach (var rule in Rules(css).Where(r => r.Selectors[0] != "@font-face"))
            {
                Assert.All(rule.Selectors, s => Assert.Contains($"[{attribute}=\"{variant.Name}\"]", s, StringComparison.Ordinal));
                Assert.All(rule.Declarations.Keys, k => Assert.StartsWith("--p4b-theme-", k, StringComparison.Ordinal));
            }
        }
    }

    [Fact]
    public void Typographies_Fonts_AreInThePackageWithTheirLicense()
    {
        foreach (var typography in BootstrapTypographies.All)
        {
            var fonts = FontUrl().Matches(Read("css", "typographies", $"{typography.Name}.css")).Select(m => m.Groups[1].Value).ToList();

            Assert.NotEmpty(fonts);
            Assert.All(fonts, f => Assert.True(File.Exists(Path.Join(Root, "fonts", f)), f));
            Assert.All(fonts, f => Assert.True(File.Exists(Path.Join(Root, "fonts", $"{f.Split('-')[0]}-OFL.txt")), f));
        }
    }

    // ------------------------------------------------------------------------------------------------------------
    // CSS (enough for these stylesheets: no nested rules other than @media).
    // ------------------------------------------------------------------------------------------------------------

    private sealed record Rule(string[] Selectors, Dictionary<string, string> Declarations);

    private static string Read(params string[] path) =>
        Comment().Replace(File.ReadAllText(Path.Join([Root, .. path])).ReplaceLineEndings("\n"), m => m.Value == "/* Typography */" ? m.Value : "");

    private static string Section(string from, string to)
    {
        var css = Read("css", "ph4blazor-variants.css");
        return css[css.IndexOf(from, StringComparison.Ordinal)..css.IndexOf(to, StringComparison.Ordinal)];
    }

    private static string Block(string css, string selector)
    {
        var start = css.IndexOf(selector, StringComparison.Ordinal);
        Assert.True(start >= 0, selector);
        var open = css.IndexOf('{', start);
        return css[(open + 1)..css.IndexOf('}', open)];
    }

    private static Dictionary<string, string> PaletteTokens(string name, bool dark) =>
        Declarations(Block(Read("css", "palettes", $"{name}.css"), dark
                ? $":where([data-p4b-palette=\"{name}\"])[data-bs-theme=\"dark\"],"
                : $"[data-p4b-palette=\"{name}\"],"))
            .ToDictionary(d => d.Key["--p4b-theme-".Length..], d => d.Value, StringComparer.Ordinal);

    private static IEnumerable<Rule> Rules(string css) =>
        RuleText().Matches(css).Select(m => new Rule(
            [.. SelectorComma().Split(m.Groups[1].Value.Trim()).Select(s => Whitespace().Replace(s.Trim(), " "))],
            Declarations(m.Groups[2].Value)));

    private static Dictionary<string, string> Declarations(string block)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match m in Declaration().Matches(block))
        {
            result[m.Groups[1].Value] = m.Groups[2].Value.Trim();
        }
        return result;
    }

    // Selector without what the layer adds, which is only valid if it does not lower the specificity: :where() and :not().
    private static string Normalize(string selector) => selector
        .Replace("\"", "", StringComparison.Ordinal)
        .Replace(":where([data-p4b-palette], [data-p4b-palette] *)", "", StringComparison.Ordinal)
        .Replace(":where(:not(.dropdown-menu-dark))", "", StringComparison.Ordinal)
        .Replace(":where([data-p4b-palette]) ", "", StringComparison.Ordinal)
        .Replace(":not(:checked)", "", StringComparison.Ordinal);

    private static bool HasHue(string value) => ColorLiteral().Matches(value).Any(m =>
    {
        var rgb = m.Groups["hex"].Success
            ? Rgb("#" + (m.Groups["hex"].Length == 3 ? string.Concat(m.Groups["hex"].Value.Select(c => $"{c}{c}")) : m.Groups["hex"].Value))
            : [.. new[] { "r", "g", "b" }.Select(g => int.Parse(m.Groups[g].Value, CultureInfo.InvariantCulture))];
        return rgb.Max() - rgb.Min() > 20; // Bootstrap's grays have up to 17.
    });

    private static int[] Rgb(string hex) =>
        [.. new[] { 1, 3, 5 }.Select(i => int.Parse(hex.AsSpan(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture))];

    private static double Contrast(string a, string b)
    {
        var (x, y) = (Luminance(a), Luminance(b));
        return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }

    private static double Luminance(string hex)
    {
        var c = Rgb(hex).Select(v => v / 255d).Select(v => v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4)).ToArray();
        return (0.2126 * c[0]) + (0.7152 * c[1]) + (0.0722 * c[2]);
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("The root of the repository (Ph4Blazor.slnx) was not found.");
    }

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"([^{};]+)\{([^{}]*)\}")]
    private static partial Regex RuleText();

    // Commas outside parentheses.
    [GeneratedRegex(@",(?![^()]*\))")]
    private static partial Regex SelectorComma();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    // The value may have ';' inside a data: URL in quotes.
    [GeneratedRegex(@"([\w-]+)\s*:\s*((?:""[^""]*""|[^;""])+)")]
    private static partial Regex Declaration();

    [GeneratedRegex(@"^(#fff(fff)?|white|var\(--bs-white\))( !important)?$")]
    private static partial Regex FixedWhite();

    [GeneratedRegex(@"var\(--(bs|p4b-theme)-(primary|secondary|success|info|warning|danger)\b")]
    private static partial Regex ThemeColor();

    [GeneratedRegex(@"var\(--p4b-theme-([\w-]+)")]
    private static partial Regex Token();

    [GeneratedRegex(@"url\(""\.\./\.\./fonts/([^""]+)""\)")]
    private static partial Regex FontUrl();

    [GeneratedRegex(@"(?:#|%23)(?<hex>[0-9a-f]{6}|[0-9a-f]{3})\b|rgba?\(\s*(?<r>\d+)\s*,\s*(?<g>\d+)\s*,\s*(?<b>\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex ColorLiteral();
}

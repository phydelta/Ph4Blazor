using System.Text.Json;
using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

/// <summary>
/// Checks the package files in the repository (src/Phydelta.Ph4Blazor.Themes.Bootstrap): that it carries no
/// JavaScript, that the Bootstrap copy is complete and aligned with the one in the Phoenix theme, and that the
/// compat layer covers all the classes emitted by <see cref="Bootstrap5StyleProvider"/>.
/// </summary>
public partial class BootstrapThemeResourcesTests
{
    private static readonly string Proyecto = Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Themes.Bootstrap");
    private static readonly string Wwwroot = Path.Combine(Proyecto, "wwwroot");

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }

    private static string Recurso(string ruta) =>
        Path.Combine(Wwwroot, ruta[BootstrapThemeAssets.BasePath.Length..].Replace('/', Path.DirectorySeparatorChar));

    [Fact]
    public void Package_SourceFiles_DoNotContainJavaScript()
    {
        var js = Directory.EnumerateFiles(Proyecto, "*", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(f => Path.GetExtension(f) is ".js" or ".mjs" or ".cjs")
            .ToArray();

        Assert.Empty(js);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void StylesheetPath_AllVariants_ExistInWwwroot(bool rtl, bool minificada)
    {
        Assert.True(File.Exists(Recurso(BootstrapThemeAssets.StylesheetPath(rtl, minificada))));
    }

    [Fact]
    public void Wwwroot_ByDefault_IncludesCompatLayerAndBootstrapLicense()
    {
        Assert.True(File.Exists(Recurso(BootstrapThemeAssets.CompatStylesheet)));
        Assert.Contains("MIT License", File.ReadAllText(Path.Combine(Wwwroot, "css", "bootstrap-LICENSE.txt")), StringComparison.Ordinal);
    }

    [Fact]
    public void Bootstrap_VersionedCopy_IsSameVersionAsPhoenixTheme()
    {
        using var lockPhoenix = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "package-lock.json")));
        var esperada = lockPhoenix.RootElement.GetProperty("packages").GetProperty("node_modules/bootstrap")
            .GetProperty("version").GetString();

        foreach (var (rtl, minificada) in new[] { (false, false), (false, true), (true, false), (true, true) })
        {
            var cabecera = File.ReadAllText(Recurso(BootstrapThemeAssets.StylesheetPath(rtl, minificada)))[..400];
            Assert.Equal(esperada, VersionDeBootstrap().Match(cabecera).Groups[1].Value);
        }

        Assert.Contains($"Bootstrap {esperada}", File.ReadAllText(Path.Combine(Proyecto, "THIRD-PARTY-NOTICES.md")), StringComparison.Ordinal);
    }

    [Fact]
    public void Bootstrap5StyleProvider_AllClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDelProveedor(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Rules_UseLogicalPropertiesInsteadOfLeftAndRight()
    {
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");

        Assert.Empty(PropiedadFisica().Matches(css).Select(m => m.Value));
    }

    [Fact]
    public void CompatLayer_Colors_OnlyUseBootstrapOrOwnVariables()
    {
        var css = Comentario().Replace(File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet)), "");

        var ajenas = Variable().Matches(css).Select(m => m.Groups[1].Value)
            .Where(v => !v.StartsWith("bs-", StringComparison.Ordinal) && !v.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct()
            .ToArray();

        Assert.Empty(ajenas);
    }

    private static IEnumerable<string> ClasesDelProveedor(IStyleProvider p)
    {
        var colores = Enum.GetValues<Color>();
        var tamanos = Enum.GetValues<Size>();
        var cadenas = new List<string>
        {
            p.FormCheck(), p.FormCheck(inline: true), p.FormCheckInput(), p.FormCheckLabel(),
            p.ThemeToggle(), p.ThemeToggleButton(),
            p.ButtonPill(), p.ButtonBlock(), p.ButtonIcon(), p.ButtonIcon(end: true), p.ButtonToolbar(), p.CloseButton(),
            p.BadgeLabel(), p.BadgeIcon(),
            p.AlertWithIcon(), p.AlertIcon(), p.AlertBody(), p.AlertHeading(),
            p.Progress(), p.ProgressStacked(), p.ProgressBar(striped: true, animated: true), p.VisuallyHidden(),
        };

        foreach (var tipo in Enum.GetValues<SpinnerType>())
        {
            cadenas.AddRange(tamanos.Select(t => p.Spinner(tipo, size: t)));
        }

        foreach (var animacion in Enum.GetValues<PlaceholderAnimation>())
        {
            cadenas.Add(p.PlaceholderGroup(animacion));
        }

        cadenas.AddRange(Enum.GetValues<PlaceholderSize>().Select(t => p.Placeholder(12, size: t)));

        foreach (var color in colores)
        {
            cadenas.Add(p.TextColor(color));
            cadenas.Add(p.BackgroundColor(color));
        }

        foreach (var color in colores.Where(c => c.IsThemeColor()))
        {
            foreach (var variante in Enum.GetValues<AlertVariant>())
            {
                cadenas.Add(p.Alert(variante, color, dismissible: true));
            }

            cadenas.Add(p.Spinner(SpinnerType.Border, color));
            cadenas.Add(p.ProgressBar(color));
            cadenas.Add(p.Placeholder(color: color));
            foreach (var variante in Enum.GetValues<ButtonVariant>())
            {
                cadenas.AddRange(tamanos.Select(t => p.Button(variante, color, t)));
            }

            foreach (var variante in Enum.GetValues<BadgeVariant>())
            {
                cadenas.Add(p.Badge(variante, color, pill: true));
            }
        }

        foreach (var tamano in tamanos)
        {
            cadenas.Add(p.ButtonGroup(tamano));
            cadenas.Add(p.ButtonGroup(tamano, vertical: true));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }

    [GeneratedRegex(@"Bootstrap\s+v(\d+\.\d+\.\d+)")]
    private static partial Regex VersionDeBootstrap();

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right)\s*:")]
    private static partial Regex PropiedadFisica();

    [GeneratedRegex(@"var\(--([a-zA-Z0-9-]+)")]
    private static partial Regex Variable();
}

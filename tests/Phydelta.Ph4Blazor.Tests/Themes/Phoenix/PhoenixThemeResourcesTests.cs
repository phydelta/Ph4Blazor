using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

/// <summary>
/// Checks <c>ph4blazor.css</c>, the hand-written sheet of the package (src/Phydelta.Ph4Blazor.Themes.Phoenix): it covers
/// the own classes (<c>p4b-*</c>) emitted by <see cref="PhoenixStyleProvider"/> that are not in
/// <c>phoenix.css</c>, and does not use physical properties (a single sheet for LTR and RTL).
/// </summary>
public partial class PhoenixThemeResourcesTests
{
    private static readonly string Hoja = Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Themes.Phoenix",
        "wwwroot", PhoenixThemeAssets.ComponentsStylesheet[PhoenixThemeAssets.BasePath.Length..].Replace('/', Path.DirectorySeparatorChar));

    private static readonly string HojaCompilada = Path.Combine(RaizDelRepositorio(), "src", "Phydelta.Ph4Blazor.Themes.Phoenix",
        "wwwroot", "css", "phoenix.css");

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

    private static string Css() => Comentario().Replace(File.ReadAllText(Hoja), "");

    /// <summary>Classes defined in the compiled <c>phoenix.css</c>; the test is skipped if the sheet is not generated (without Node).</summary>
    private static HashSet<string> DefinidasEnLaHojaCompilada()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");
        return SelectorDeClase().Matches(Comentario().Replace(File.ReadAllText(HojaCompilada), ""))
            .Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
    }

    [Fact]
    public void ComponentSheet_OwnProviderClasses_AreDefined()
    {
        var p = new PhoenixStyleProvider();
        var propias = new[] { p.AccordionSummary(), p.CarouselPauseButton(), p.LightboxMedia(), p.NavbarDropdownScroll(), p.AppLauncherBody() }
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .ToArray();
        var definidas = SelectorDeClase().Matches(Css()).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        Assert.NotEmpty(propias);
        Assert.All(propias, c => Assert.Contains(c, definidas));
    }

    [Fact]
    public void ComponentSheet_AccordionDegradation_UsesPhoenixVariables()
    {
        var css = Css();

        Assert.Contains("[open] > .p4b-accordion-summary > .accordion-button.collapsed {", css, StringComparison.Ordinal);
        Assert.Contains("var(--phoenix-accordion-active-bg)", css, StringComparison.Ordinal);
        Assert.DoesNotContain("--bs-", css, StringComparison.Ordinal);
    }

    [Fact]
    public void ComponentSheet_WithoutPhysicalProperties()
    {
        Assert.DoesNotMatch(PropiedadFisica(), Css());
    }

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right)\s*:")]
    private static partial Regex PropiedadFisica();
}

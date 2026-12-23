using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Select and MultiSelect classes (#21). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_SelectClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeSelect(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Select_OwnSectionWithFocusAndFloatingLabel()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("Select (#21)", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-select-control:focus-within", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-select-open .p4b-select-menu", compat, StringComparison.Ordinal);
        Assert.Contains(".form-floating > .p4b-select ~ label", compat, StringComparison.Ordinal);
    }

    /// <summary>All the Select and MultiSelect classes a provider can return (also for the Phoenix theme).</summary>
    internal static IEnumerable<string> ClasesDeSelect(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Select(multiple: true, open: true, disabled: true), p.SelectSearch(), p.SelectTag(), p.SelectTagRemove(),
            p.SelectClear(), p.SelectMenu(), p.SelectList(), p.SelectGroup(), p.SelectGroupHeader(),
            p.SelectOption(active: true, selected: true, disabled: true), p.SelectStatus(),
        };
        cadenas.AddRange(new[] { Size.Small, Size.Medium, Size.Large }.Select(t => p.SelectControl(t)));

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}

using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the dropdown menu classes (M2, issue #15). Kept apart from the main file so as not to mix them
// with those of the other components.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_DropdownClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeDropdown(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void BootstrapCss_MenuAlignmentProperty_IsTheOneReadByPositioning()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet));

        var propiedad = new Bootstrap5StyleProvider().DropdownPositionProperty();

        Assert.Matches($@"\.dropdown-menu-end\s*\{{\s*{Regex.Escape(propiedad)}:\s*end", css);
    }

    private static IEnumerable<string> ClasesDeDropdown(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.DropdownToggle(split: true, caret: false), p.DropdownItem(active: true, disabled: true),
            p.DropdownItemText(), p.DropdownHeader(), p.DropdownDivider(),
        };

        foreach (var direccion in Enum.GetValues<Placement>())
        {
            cadenas.Add(p.Dropdown(direccion));
            cadenas.Add(p.Dropdown(direccion, group: true));
        }

        foreach (var alineacion in new[] { Alignment.Start, Alignment.End }) // Center does not exist for menus.
        {
            foreach (var punto in Enum.GetValues<Breakpoint>())
            {
                cadenas.Add(p.DropdownMenu(alineacion, alineacion, punto));
            }
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}

using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the Modal, Offcanvas and Toast classes (M2, issue #17). Kept apart from the main file so as not to mix them
// with those of the other components.
public partial class BootstrapThemeResourcesTests
{
    // State classes that the components add themselves (transition and bounce of the static backdrop).
    private static readonly string[] ClasesDeEstadoDeSuperposiciones =
        ["fade", "show", "showing", "hiding", "modal-static", "btn-close", "btn-close-white"];

    [Fact]
    public void Bootstrap5StyleProvider_OverlayClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeSuperposiciones(new Bootstrap5StyleProvider())
            .Concat(ClasesDeEstadoDeSuperposiciones)
            .Distinct()
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_ContainedOffcanvas_DefinesPanelBackgroundAndReducedMotion()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("Modal, Offcanvas and Toast (#17)", compat, StringComparison.Ordinal);
        Assert.Contains(".p4b-offcanvas.show", compat, StringComparison.Ordinal);
        Assert.Contains("~ .p4b-offcanvas-backdrop", compat, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion", compat, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDeSuperposiciones(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.Modal(), p.ModalContent(), p.ModalHeader(), p.ModalTitle(), p.ModalBody(), p.ModalFooter(),
            p.ModalCloseButton(), p.ModalBackdrop(),
            p.OffcanvasHeader(), p.OffcanvasTitle(), p.OffcanvasBody(), p.OffcanvasBackdrop(),
            p.ContainedOffcanvasContainer(),
            p.ToastHeader(), p.ToastTitle(), p.ToastSubtitle(), p.ToastBody(), p.ToastBodyRow(), p.ToastContainer(),
        };

        foreach (var tamano in Enum.GetValues<ModalSize>())
        {
            foreach (var pantalla in Enum.GetValues<ModalFullscreen>())
            {
                cadenas.Add(p.ModalDialog(tamano, centered: true, scrollable: true, pantalla));
            }
        }

        foreach (var posicion in Enum.GetValues<Placement>())
        {
            cadenas.Add(p.ContainedOffcanvas(posicion, @fixed: true));
            foreach (var punto in Enum.GetValues<Breakpoint>())
            {
                cadenas.Add(p.Offcanvas(posicion, punto));
            }
        }

        foreach (var punto in Enum.GetValues<Breakpoint>())
        {
            cadenas.Add(p.ContainedOffcanvasBackdrop(punto));
        }

        foreach (var color in Enum.GetValues<Color>())
        {
            cadenas.Add(p.Toast(color));
            cadenas.Add(p.ToastCloseButton(header: true, color));
            cadenas.Add(p.ToastCloseButton(header: false, color));
        }

        foreach (var posicion in Enum.GetValues<ToastPosition>())
        {
            cadenas.Add(p.ToastContainer(posicion, @fixed: true));
            cadenas.Add(p.ToastContainer(posicion, @fixed: false));
        }

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}

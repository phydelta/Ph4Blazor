using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

// Coverage of the form classes (#19, #20). Kept apart from the main file.
public partial class BootstrapThemeResourcesTests
{
    [Fact]
    public void Bootstrap5StyleProvider_FormClasses_AreDefinedInBootstrapOrCompatLayer()
    {
        var css = File.ReadAllText(Recurso(BootstrapThemeAssets.Stylesheet))
            + File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));
        var definidas = SelectorDeClase().Matches(css).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = ClasesDeFormularios(new Bootstrap5StyleProvider())
            .Where(c => !definidas.Contains(c))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(faltan);
    }

    [Fact]
    public void CompatLayer_Forms_IconsAndFieldWithoutArrows()
    {
        var compat = File.ReadAllText(Recurso(BootstrapThemeAssets.CompatStylesheet));

        Assert.Contains("Formularios (#19, #20)", compat, StringComparison.Ordinal);
        Assert.Contains(".form-icon-container .form-icon-label", compat, StringComparison.Ordinal);
        Assert.Contains(".input-spin-none::-webkit-inner-spin-button", compat, StringComparison.Ordinal);
    }

    private static IEnumerable<string> ClasesDeFormularios(IStyleProvider p)
    {
        var cadenas = new List<string>
        {
            p.FieldValidation(true), p.FieldValidation(false), p.FormRange(), p.FormSwitch(inline: true),
            p.FormCheckInputStandalone(), p.FormHelp(), p.FormField(horizontal: true), p.FormFieldTooltip(),
            p.FloatingLabel(), p.FormIconLabel(), p.ValidationSummaryList(), p.InputGroupText(), p.InputSpinNone(),
            p.FormLabelHorizontal(Breakpoint.Small, 2, Size.Small, legend: true), p.FormLabelHorizontal(Breakpoint.Large, 3, Size.Large),
            p.FormControlColumn(Breakpoint.Small, 10), p.FormControlColumn(Breakpoint.Large, 9),
            p.ValidationFeedback(true), p.ValidationFeedback(false), p.ValidationFeedback(true, tooltip: true),
            p.ValidationFeedback(false, tooltip: true),
        };

        foreach (var tamano in new[] { Size.Small, Size.Medium, Size.Large })
        {
            cadenas.Add(p.FormInput(tamano));
            cadenas.Add(p.FormSelect(tamano));
            cadenas.Add(p.InputGroup(tamano, wrap: false, hasValidation: true));
            cadenas.Add(p.QuantityGroup(tamano));
            cadenas.Add(p.QuantityButton(tamano));
            cadenas.Add(p.QuantityInput(tamano));
        }

        cadenas.Add(p.FormInput(plaintext: true));

        return cadenas.SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct();
    }
}

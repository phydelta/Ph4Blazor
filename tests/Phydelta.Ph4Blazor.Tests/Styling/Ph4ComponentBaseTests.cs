using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

public class Ph4ComponentBaseTests : Ph4BlazorTestContext
{
    [Fact]
    public void Render_DefaultProvider_UsesBootstrapClasses()
    {
        var cut = Render<BotonDePrueba>(p => p.Add(c => c.Variant, ButtonVariant.Neutral).AddChildContent("Hola"));

        Assert.IsType<Bootstrap5StyleProvider>(Services.GetRequiredService<IStyleProvider>());
        cut.Find("button").ShouldHaveClasses("btn", "btn-outline-primary").ShouldNotHaveClasses("btn-phoenix-primary");
    }

    [Fact]
    public void Render_WithClassStyleAndAttributes_MergesWithoutReplacingGenerated()
    {
        var cut = Render<BotonDePrueba>(p => p
            .Add(c => c.Id, "guardar")
            .Add(c => c.Class, "mt-2 btn")
            .Add(c => c.Style, "min-width: 8rem; color: red")
            .AddUnmatched("aria-label", "Guardar")
            .AddUnmatched("type", "submit"));

        var boton = cut.Find("button")
            .ShouldHaveClasses("btn", "btn-primary", "mt-2")
            .ShouldHaveNoDuplicateClasses()
            .ShouldHaveAria("label", "Guardar");
        Assert.Equal("guardar", boton.Id);
        Assert.Equal("min-width: 8rem; color: red", boton.GetAttribute("style"));
        Assert.Equal("button", boton.GetAttribute("type"));
    }

    [Fact]
    public void Render_ProviderReplacedInDi_ChangesClassesWithoutTouchingComponent()
    {
        Services.AddPh4Blazor().UseStyleProvider<ProveedorDePrueba>();

        var cut = Render<BotonDePrueba>(p => p.Add(c => c.Variant, ButtonVariant.Neutral).Add(c => c.Size, Size.Small));

        cut.Find("button")
            .ShouldHaveClasses("btn", "btn-phoenix-primary", "btn-sm")
            .ShouldNotHaveClasses("btn-outline-primary");
    }

    [Fact]
    public void UseStyleProvider_WithInstance_RegistersItAndAddPh4BlazorDoesNotReplaceIt()
    {
        var services = new ServiceCollection();
        var proveedor = new ProveedorDePrueba();

        services.AddPh4Blazor().UseStyleProvider(proveedor);
        services.AddPh4Blazor();

        Assert.Same(proveedor, services.BuildServiceProvider().GetRequiredService<IStyleProvider>());
        Assert.Single(services, d => d.ServiceType == typeof(IStyleProvider));
    }

    private sealed class ProveedorDePrueba : Bootstrap5StyleProvider
    {
        protected override string ButtonNeutralVariant(Color color) => $"btn-phoenix-{color.ToCssName()}";
    }
}

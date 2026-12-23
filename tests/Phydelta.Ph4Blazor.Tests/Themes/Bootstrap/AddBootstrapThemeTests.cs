using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Bootstrap;

public class AddBootstrapThemeTests
{
    [Fact]
    public void AddBootstrapTheme_AfterAddPh4Blazor_RegistersBootstrapProvider()
    {
        var services = new ServiceCollection();

        var builder = services.AddPh4Blazor();
        var devuelto = builder.AddBootstrapTheme();

        using var proveedor = services.BuildServiceProvider();
        Assert.Same(builder, devuelto);
        Assert.IsType<Bootstrap5StyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
        Assert.Single(services, d => d.ServiceType == typeof(IStyleProvider));
    }

    [Fact]
    public void AddBootstrapTheme_AfterAddPhoenixTheme_ReplacesPhoenixProvider()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddPhoenixTheme().AddBootstrapTheme();

        using var proveedor = services.BuildServiceProvider();
        Assert.IsType<Bootstrap5StyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
        Assert.Single(services, d => d.ServiceType == typeof(IStyleProvider));
    }

    [Fact]
    public void AddPhoenixTheme_AfterAddBootstrapTheme_ReplacesBootstrapProvider()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddBootstrapTheme().AddPhoenixTheme();

        using var proveedor = services.BuildServiceProvider();
        Assert.IsType<PhoenixStyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
    }

    [Fact]
    public void AddBootstrapTheme_AddPh4BlazorAfter_DoesNotUndoTheme()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddPhoenixTheme().AddBootstrapTheme();
        services.AddPh4Blazor();

        using var proveedor = services.BuildServiceProvider();
        Assert.IsType<Bootstrap5StyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
    }

    [Fact]
    public void AddBootstrapTheme_OwnProviderAfter_RespectsIt()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddBootstrapTheme().UseStyleProvider<ProveedorPropio>();

        using var proveedor = services.BuildServiceProvider();
        Assert.IsType<ProveedorPropio>(proveedor.GetRequiredService<IStyleProvider>());
    }

    [Fact]
    public void AddBootstrapTheme_WithoutConfiguration_UsesDefaultOptions()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddBootstrapTheme();

        using var proveedor = services.BuildServiceProvider();
        var opciones = proveedor.GetRequiredService<IOptions<BootstrapThemeOptions>>().Value;
        Assert.True(opciones.Minified);
        Assert.True(opciones.IncludeCompat);
    }

    [Fact]
    public void AddBootstrapTheme_WithConfiguration_AppliesIt()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddBootstrapTheme(o =>
        {
            o.Minified = false;
            o.IncludeCompat = false;
        });

        using var proveedor = services.BuildServiceProvider();
        var opciones = proveedor.GetRequiredService<IOptions<BootstrapThemeOptions>>().Value;
        Assert.False(opciones.Minified);
        Assert.False(opciones.IncludeCompat);
    }

    [Fact]
    public void AddBootstrapTheme_NullBuilder_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => BootstrapThemeBuilderExtensions.AddBootstrapTheme(null!));
    }

    private sealed class ProveedorPropio : Bootstrap5StyleProvider;
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

public class AddPhoenixThemeTests
{
    [Fact]
    public void AddPhoenixTheme_AfterAddPh4Blazor_ReplacesProviderWithPhoenix()
    {
        var services = new ServiceCollection();

        var builder = services.AddPh4Blazor();
        var devuelto = builder.AddPhoenixTheme();

        using var proveedor = services.BuildServiceProvider();
        Assert.Same(builder, devuelto);
        Assert.IsType<PhoenixStyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
        Assert.Single(services, d => d.ServiceType == typeof(IStyleProvider));
    }

    [Fact]
    public void AddPhoenixTheme_AddPh4BlazorAfter_DoesNotUndoTheme()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddPhoenixTheme();
        services.AddPh4Blazor();

        using var proveedor = services.BuildServiceProvider();
        Assert.IsType<PhoenixStyleProvider>(proveedor.GetRequiredService<IStyleProvider>());
    }

    [Fact]
    public void AddPhoenixTheme_WithoutConfiguration_UsesDefaultOptions()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddPhoenixTheme();

        using var proveedor = services.BuildServiceProvider();
        var opciones = proveedor.GetRequiredService<IOptions<PhoenixThemeOptions>>().Value;
        Assert.Equal(PhoenixFont.SelfHosted, opciones.Font);
        Assert.True(opciones.Minified);
    }

    [Fact]
    public void AddPhoenixTheme_WithConfiguration_AppliesIt()
    {
        var services = new ServiceCollection();

        services.AddPh4Blazor().AddPhoenixTheme(o =>
        {
            o.Font = PhoenixFont.GoogleFonts;
        });

        using var proveedor = services.BuildServiceProvider();
        var opciones = proveedor.GetRequiredService<IOptions<PhoenixThemeOptions>>().Value;
        Assert.Equal(PhoenixFont.GoogleFonts, opciones.Font);
    }

    [Fact]
    public void AddPhoenixTheme_NullBuilder_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => PhoenixThemeBuilderExtensions.AddPhoenixTheme(null!));
    }
}

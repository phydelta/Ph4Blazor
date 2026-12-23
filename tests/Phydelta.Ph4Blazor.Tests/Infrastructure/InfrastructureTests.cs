using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Phydelta.Ph4Blazor.Tests.Infrastructure.Ejemplo;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>Example tests that validate the base context and the common helpers.</summary>
public class InfrastructureTests : Ph4BlazorTestContext
{
    [Fact]
    public void Context_Created_RegistersPh4BlazorAndStrictJsInterop()
    {
        Assert.Equal(JSRuntimeMode.Strict, JSInterop.Mode);
        Assert.NotNull(Services.GetRequiredService<IOptions<Ph4BlazorOptions>>().Value);
    }

    [Fact]
    public void AddPh4Blazor_WithConfiguration_AppliesConfigurationAndReturnsServices()
    {
        var services = new ServiceCollection();
        var configurado = false;

        var builder = services.AddPh4Blazor(_ => configurado = true);
        _ = services.BuildServiceProvider().GetRequiredService<IOptions<Ph4BlazorOptions>>().Value;

        Assert.Same(services, builder.Services);
        Assert.True(configurado);
    }

    [Fact]
    public void Render_WithAdditionalClass_MergesClassesWithoutReplacing()
    {
        var cut = Render<ComponenteDeEjemplo>(p => p
            .Add(c => c.Class, "mt-2")
            .AddChildContent("Hola"));

        cut.Find("button")
            .ShouldHaveClasses("btn", "btn-primary", "mt-2")
            .ShouldNotHaveClasses("btn-secondary")
            .ShouldHaveNoDuplicateClasses();
    }

    [Fact]
    public void Click_Collapsed_ExpandsAndNotifiesChange()
    {
        bool? notificado = null;
        var cut = Render<ComponenteDeEjemplo>(p => p
            .Add(c => c.ExpandidoChanged, (bool v) => notificado = v)
            .AddUnmatched("aria-controls", "panel"));

        cut.Find("button")
            .ShouldHaveRole("switch")
            .ShouldHaveAria("expanded", "false")
            .ShouldHaveAria("aria-controls", "panel")
            .Click();

        cut.Find("button").ShouldHaveAria("expanded", "true").ShouldNotHaveAria("label");
        Assert.True(notificado);
    }
}

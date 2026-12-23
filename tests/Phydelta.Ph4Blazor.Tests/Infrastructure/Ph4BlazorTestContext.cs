using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// Base bUnit context for the component tests: registers Ph4Blazor with
/// <c>AddPh4Blazor()</c> and leaves the JS interop in strict mode (every JS call has to
/// be declared with <c>JSInterop.Setup*</c>/<c>SetupModule</c>, or the test fails).
/// </summary>
/// <remarks>
/// <para>Usage: <c>public class BotonTests : Ph4BlazorTestContext</c>. xUnit creates one instance per test,
/// so each test has its own container and its own renderer.</para>
/// <para><b>Render mode.</b> By default the components render as Interactive Server already connected
/// (<see cref="Interactivo"/>). For Static SSR call <see cref="UsarStaticSsr"/> and for prerender
/// call <see cref="UsarPrerender"/> together with <c>ps.SetAssignedRenderMode(RenderMode.InteractiveServer)</c>. The
/// default <see cref="RendererInfo"/> is applied on the first <c>Render</c> (not in the constructor: setting it
/// initializes the container and the tests could no longer register services).</para>
/// </remarks>
public abstract class Ph4BlazorTestContext : BunitContext
{
    private bool _rendererInfoFijado;

    protected Ph4BlazorTestContext()
    {
        JSInterop.Mode = JSRuntimeMode.Strict;
        Services.AddPh4Blazor();
    }

    /// <summary>Interactive renderer (Interactive Server already connected).</summary>
    protected static RendererInfo Interactivo { get; } = new("Server", isInteractive: true);

    /// <summary>Renderer without interactivity: Static SSR or prerender, depending on the assigned mode.</summary>
    protected static RendererInfo Estatico { get; } = new("Static", isInteractive: false);

    /// <summary>
    /// Static SSR: non-interactive renderer and no assigned mode (events are never dispatched).
    /// </summary>
    protected void UsarStaticSsr() => SetRendererInfo(Estatico);

    /// <summary>
    /// Prerender: non-interactive renderer. Combine it with <c>ps.SetAssignedRenderMode(RenderMode.InteractiveServer)</c>
    /// (or WebAssembly/Auto) when rendering the component.
    /// </summary>
    protected void UsarPrerender() => SetRendererInfo(Estatico);

    /// <inheritdoc cref="BunitContext.SetRendererInfo(RendererInfo)"/>
    public new void SetRendererInfo(RendererInfo? rendererInfo)
    {
        _rendererInfoFijado = true;
        base.SetRendererInfo(rendererInfo);
    }

    /// <inheritdoc cref="BunitContext.Render{TComponent}(Action{ComponentParameterCollectionBuilder{TComponent}})"/>
    public new IRenderedComponent<TComponent> Render<TComponent>(
        Action<ComponentParameterCollectionBuilder<TComponent>>? parameterBuilder = null)
        where TComponent : IComponent
    {
        AsegurarRendererInfo();
        return base.Render(parameterBuilder);
    }

    /// <inheritdoc cref="BunitContext.Render{TComponent}(RenderFragment)"/>
    public new IRenderedComponent<TComponent> Render<TComponent>(RenderFragment renderFragment)
        where TComponent : IComponent
    {
        AsegurarRendererInfo();
        return base.Render<TComponent>(renderFragment);
    }

    /// <inheritdoc cref="BunitContext.Render(RenderFragment)"/>
    public new IRenderedComponent<IComponent> Render(RenderFragment renderFragment)
    {
        AsegurarRendererInfo();
        return base.Render(renderFragment);
    }

    private void AsegurarRendererInfo()
    {
        if (!_rendererInfoFijado)
        {
            SetRendererInfo(Interactivo);
        }
    }
}

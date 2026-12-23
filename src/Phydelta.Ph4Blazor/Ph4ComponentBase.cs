using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of the Ph4Blazor components: common parameters (<see cref="Id"/>, <see cref="Class"/>,
/// <see cref="Style"/>, <see cref="AdditionalAttributes"/>) and access to the theme's
/// <see cref="IStyleProvider"/> (ADR-001).
/// </summary>
/// <remarks>
/// <para>The consumer's classes and styles are <b>combined</b> with the generated ones, never replace them: use
/// <see cref="CombineClass(string?)"/> and <see cref="CombineStyle(string?)"/> on the root element and put
/// <c>@attributes="AdditionalAttributes"</c> <b>before</b> the component's own attributes so that these take precedence.</para>
/// <para>See <c>docs/components.md</c>.</para>
/// </remarks>
public abstract class Ph4ComponentBase : ComponentBase
{
    /// <summary>The <c>id</c> attribute of the root element.</summary>
    [Parameter] public string? Id { get; set; }

    /// <summary>Additional CSS classes; they are added to the component's own.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Additional inline style; it is combined with the component's own and takes precedence over it.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Additional HTML attributes (<c>aria-*</c>, <c>data-*</c>, <c>title</c>…) of the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Class provider of the theme registered in DI.</summary>
    [Inject] protected IStyleProvider StyleProvider { get; set; } = default!;

    // Optional (ADR-007): without a registered IPh4Texts, the library's resources are used.
    [Inject] private IServiceProvider ComponentServices { get; set; } = default!;

    private IPh4Texts? _texts;

    /// <summary>
    /// Internal texts (ADR-007): the <see cref="IPh4Texts"/> registered in DI or, if there is none,
    /// <see cref="Ph4Texts.Default"/> (resources in Spanish and English depending on
    /// <see cref="System.Globalization.CultureInfo.CurrentUICulture"/>).
    /// </summary>
    protected IPh4Texts Texts => _texts ??= ComponentServices.GetService<IPh4Texts>() ?? Ph4Texts.Default;

    /// <summary>
    /// <c>href</c> to render for <paramref name="href"/>: an anchor on the page itself (<c>#section</c>) is
    /// returned relative to the current page (<c>route?query#section</c>), because with <c>&lt;base href="/"&gt;</c> the
    /// browser would resolve it against the root and leave the page (Blazor's enhanced navigation would load the
    /// home page). Any other value is returned unchanged.
    /// </summary>
    protected string? ResolveAnchorHref(string? href)
    {
        if (href is not { Length: > 1 } || href[0] != '#' ||
            ComponentServices.GetService<NavigationManager>() is not { } navigation)
        {
            return href;
        }

        string relative;
        try
        {
            relative = navigation.ToBaseRelativePath(navigation.Uri);
        }
        catch (InvalidOperationException)
        {
            return href; // NavigationManager not initialized (outside a circuit or a request).
        }

        var fragment = relative.IndexOf('#', StringComparison.Ordinal);
        return (fragment < 0 ? relative : relative[..fragment]) + href;
    }

    /// <summary>
    /// Culture of a <see cref="Ph4Culture"/> that contains the component, or <see langword="null"/> if there is none
    /// (ADR-007, "Local culture").
    /// </summary>
    [CascadingParameter(Name = Ph4Culture.CascadingValueName)]
    private CultureInfo? CascadedCulture { get; set; }

    /// <summary>
    /// Culture for formats (numbers, dates, and composite texts): that of a <see cref="Ph4Culture"/> that
    /// contains the component or, if there is none, <see cref="CultureInfo.CurrentCulture"/>.
    /// </summary>
    protected CultureInfo Culture => CascadedCulture ?? CultureInfo.CurrentCulture;

    /// <summary>
    /// Culture of the internal texts: that of a <see cref="Ph4Culture"/> that contains the component or, if there is
    /// none, <see cref="CultureInfo.CurrentUICulture"/>.
    /// </summary>
    protected CultureInfo UICulture => CascadedCulture ?? CultureInfo.CurrentUICulture;

    /// <summary>
    /// Internal text for <paramref name="key"/> (<see cref="Ph4TextKeys"/>) in <see cref="UICulture"/> (that of a
    /// <see cref="Ph4Culture"/> or the current one). Pattern for text parameters:
    /// <c>[Parameter] public string? CloseLabel { get; set; }</c> and <c>CloseLabel ?? GetText(Ph4TextKeys.Close)</c>.
    /// </summary>
    protected string GetText(string key) =>
        CascadedCulture is null ? Texts.Get(key) : Texts.Get(key, CascadedCulture);

    /// <summary>
    /// Internal text for <paramref name="key"/> with a composite format (<c>"{0} of {1}"</c>), filled in with
    /// <see cref="Culture"/>.
    /// </summary>
    protected string FormatText(string key, params object?[] args) => string.Format(Culture, GetText(key), args);

    /// <summary>
    /// Text with composite formatting, filled in with <see cref="Culture"/>: <paramref name="format"/> (the component's text
    /// parameter) or, without it, the internal text of <paramref name="key"/>.
    /// </summary>
    private protected string FormatTextOr(string? format, string key, params object?[] args) =>
        string.Format(Culture, format ?? GetText(key), args);

    /// <summary>
    /// Combines the component's classes with <see cref="Class"/> (without duplicates). Returns
    /// <see langword="null"/> if there are none, so as not to emit an empty <c>class</c>.
    /// </summary>
    protected string? CombineClass(string? componentClasses) =>
        new CssBuilder(componentClasses).AddClass(Class).Build();

    /// <summary>
    /// Combines the classes of a <see cref="CssBuilder"/> with <see cref="Class"/>.
    /// </summary>
    protected string? CombineClass(CssBuilder componentClasses)
    {
        ArgumentNullException.ThrowIfNull(componentClasses);
        return componentClasses.AddClass(Class).Build();
    }

    /// <summary>
    /// Combines the component's style with <see cref="Style"/>; if both declare the same property, the one from
    /// <see cref="Style"/> wins.
    /// </summary>
    protected string? CombineStyle(string? componentStyle) =>
        new StyleBuilder(componentStyle).AddStyle(Style).Build();

    /// <summary>
    /// Value of an attribute in <see cref="AdditionalAttributes"/>, or <see langword="null"/> if it is absent. It serves as
    /// a fallback when an own parameter that emits the same attribute is null: an attribute with a
    /// <see langword="null"/> value written after <c>@attributes</c> removes the one the consumer set.
    /// </summary>
    /// <example><c>aria-label="@(AriaLabel ?? GetAdditionalAttribute("aria-label"))"</c></example>
    protected object? GetAdditionalAttribute(string name) =>
        AdditionalAttributes is not null && AdditionalAttributes.TryGetValue(name, out var valor) ? valor : null;

    /// <summary>Combines the style of a <see cref="StyleBuilder"/> with <see cref="Style"/>.</summary>
    protected string? CombineStyle(StyleBuilder componentStyle)
    {
        ArgumentNullException.ThrowIfNull(componentStyle);
        return componentStyle.AddStyle(Style).Build();
    }

    // Render modes (ADR-002, docs/render-modes.md). Common criterion for deciding the degradation.

    /// <summary>
    /// <see langword="true"/> if the component is rendered in <b>Static SSR</b> and will never be interactive: it has
    /// no interactive render mode assigned (<see cref="ComponentBase.AssignedRenderMode"/> is
    /// <see langword="null"/>) and the renderer is not interactive. Its <see cref="EventCallback"/> and
    /// <c>@onclick</c> will never fire.
    /// </summary>
    /// <remarks>
    /// <para>Use it so as not to leave "dead" interactive elements in Static SSR: disable them, do not render them, or replace
    /// them with a non-event alternative (links, forms, <c>&lt;details&gt;</c>).
    /// Each component documents what it does in its <c>remarks</c> and in <c>docs/render-modes.md</c>.</para>
    /// <para>It is <see langword="false"/> during the <b>prerender</b> of an interactive component (see
    /// <see cref="IsPrerendering"/>): this way the prerendered HTML is the same as the first interactive render
    /// and there is no flicker or layout shift when interactivity starts.</para>
    /// <para>The .NET documentation criterion: <c>AssignedRenderMode is null</c> means Static SSR. It also checks
    /// <see cref="RendererInfo.IsInteractive"/> because some hosts (BlazorWebView, bUnit) are
    /// interactive without an assigned mode.</para>
    /// <para>In bUnit tests the renderer is set with <c>SetRendererInfo(new RendererInfo("Static", false))</c>
    /// (Static SSR) or <c>SetRendererInfo(new RendererInfo("Server", true))</c> (interactive), and the prerender with
    /// <c>ps.SetAssignedRenderMode(RenderMode.InteractiveServer)</c> on a non-interactive renderer.</para>
    /// </remarks>
    protected bool IsStaticRendering => AssignedRenderMode is null && !RendererInfo.IsInteractive;

    /// <summary>
    /// <see langword="true"/> during the <b>prerender</b>: the component has an interactive mode assigned
    /// (Server, WebAssembly, or Auto) but is still rendered on the server without interactivity. Events
    /// will work as soon as the circuit or WebAssembly starts; JavaScript (<c>IJSRuntime</c>) is not yet
    /// available.
    /// </summary>
    /// <remarks>
    /// Do not change the markup based on this property unless it is essential: the interactive render replaces
    /// the prerendered one and any difference shows as a flicker. For JS, use
    /// <c>OnAfterRenderAsync(firstRender)</c>, which never runs during prerendering.
    /// </remarks>
    protected bool IsPrerendering => AssignedRenderMode is not null && !RendererInfo.IsInteractive;
}

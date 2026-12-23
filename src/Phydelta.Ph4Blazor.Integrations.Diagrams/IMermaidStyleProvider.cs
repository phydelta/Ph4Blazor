using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Integrations.Diagrams;

/// <summary>
/// Classes of <see cref="MermaidDiagram"/> (#126) with the theme's look: an extension of <see cref="IStyleProvider"/> that
/// lives in this package so the core contract does not depend on it (like <c>IQuickGridStyleProvider</c>).
/// </summary>
/// <remarks>
/// <para>All methods have a default implementation, built with Bootstrap 5.3 classes and with
/// <see cref="IStyleProvider.Alert"/> and <see cref="IStyleProvider.Button"/>: a theme does not have to do anything. To
/// change any of them, the theme's provider also implements this interface and defines the methods it changes (for example,
/// <c>class MyTheme : Bootstrap5StyleProvider, IMermaidStyleProvider</c>).</para>
/// <para>The component uses this interface if the registered <see cref="IStyleProvider"/> implements it and, if not, the
/// default values (<see cref="MermaidStyleProviderExtensions"/>). The <c>p4b-mermaid*</c> rules go in the package's own CSS
/// (<c>MermaidDiagram.razor.css</c>).</para>
/// <para>As with <see cref="IStyleProvider"/>, new members are added with a default implementation.</para>
/// </remarks>
public interface IMermaidStyleProvider : IStyleProvider
{
    /// <summary>
    /// Container of a <see cref="MermaidDiagram"/>: <c>p4b-mermaid</c>; in Static SSR (the diagram's text is shown),
    /// <c>p4b-mermaid p4b-mermaid-static</c>.
    /// </summary>
    /// <param name="interactive">Whether there is interactivity (in Static SSR, <see langword="false"/>).</param>
    string MermaidDiagram(bool interactive = true) => MermaidStyleDefaults.Diagram(interactive);

    /// <summary>
    /// Element where Mermaid draws the SVG: <c>p4b-mermaid-canvas</c> (the SVG fits the width, centered). While there is no
    /// diagram (prerendering, module loading), a placeholder with a minimum height:
    /// <c>p4b-mermaid-canvas p4b-mermaid-placeholder bg-body-tertiary rounded</c>.
    /// </summary>
    /// <param name="placeholder">Whether no diagram has been drawn yet.</param>
    string MermaidDiagramCanvas(bool placeholder = false) => MermaidStyleDefaults.Canvas(placeholder);

    /// <summary>
    /// Text of the diagram without interactivity (Static SSR), in a <c>&lt;pre&gt;</c>:
    /// <c>p4b-mermaid-source bg-body-tertiary border rounded p-3 small mb-0</c>.
    /// </summary>
    string MermaidDiagramSource() => MermaidStyleDefaults.Source;

    /// <summary>
    /// Syntax error under the diagram (<c>role="alert"</c>): the <see cref="AlertVariant.Subtle"/>
    /// <see cref="Color.Danger"/> alert with <c>p4b-mermaid-error small py-2 mt-2 mb-0</c>.
    /// </summary>
    string MermaidDiagramError() => MermaidStyleDefaults.Error(this);

    /// <summary>
    /// Action bar (copy the code, download SVG and PNG):
    /// <c>p4b-mermaid-toolbar d-flex flex-wrap justify-content-end gap-1 mb-2</c>.
    /// </summary>
    string MermaidDiagramToolbar() => MermaidStyleDefaults.Toolbar;

    /// <summary>Toolbar button: the small secondary <see cref="ButtonVariant.Neutral"/> button with <c>p4b-mermaid-button</c>.</summary>
    string MermaidDiagramButton() => MermaidStyleDefaults.Button(this);
}

/// <summary>
/// Classes of <see cref="MermaidDiagram"/> from any <see cref="IStyleProvider"/>: those of
/// <see cref="IMermaidStyleProvider"/> if the provider implements it and, if not, its default values.
/// </summary>
public static class MermaidStyleProviderExtensions
{
    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagram"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="interactive">Whether there is interactivity (in Static SSR, <see langword="false"/>).</param>
    public static string MermaidDiagram(this IStyleProvider styles, bool interactive = true)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagram(interactive) : MermaidStyleDefaults.Diagram(interactive);
    }

    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagramCanvas"/>
    /// <param name="styles">Style provider of the theme.</param>
    /// <param name="placeholder">Whether no diagram has been drawn yet.</param>
    public static string MermaidDiagramCanvas(this IStyleProvider styles, bool placeholder = false)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagramCanvas(placeholder) : MermaidStyleDefaults.Canvas(placeholder);
    }

    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagramSource"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string MermaidDiagramSource(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagramSource() : MermaidStyleDefaults.Source;
    }

    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagramError"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string MermaidDiagramError(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagramError() : MermaidStyleDefaults.Error(styles);
    }

    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagramToolbar"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string MermaidDiagramToolbar(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagramToolbar() : MermaidStyleDefaults.Toolbar;
    }

    /// <inheritdoc cref="IMermaidStyleProvider.MermaidDiagramButton"/>
    /// <param name="styles">Style provider of the theme.</param>
    public static string MermaidDiagramButton(this IStyleProvider styles)
    {
        ArgumentNullException.ThrowIfNull(styles);
        return styles is IMermaidStyleProvider mermaid ? mermaid.MermaidDiagramButton() : MermaidStyleDefaults.Button(styles);
    }
}

/// <summary>Default values of <see cref="IMermaidStyleProvider"/>.</summary>
internal static class MermaidStyleDefaults
{
    internal const string Source = "p4b-mermaid-source bg-body-tertiary border rounded p-3 small mb-0";

    internal const string Toolbar = "p4b-mermaid-toolbar d-flex flex-wrap justify-content-end gap-1 mb-2";

    internal static string Diagram(bool interactive) => interactive ? "p4b-mermaid" : "p4b-mermaid p4b-mermaid-static";

    internal static string Canvas(bool placeholder) =>
        placeholder ? "p4b-mermaid-canvas p4b-mermaid-placeholder bg-body-tertiary rounded" : "p4b-mermaid-canvas";

    internal static string Error(IStyleProvider styles) =>
        new CssBuilder(styles.Alert(AlertVariant.Subtle, Color.Danger)).AddClass("p4b-mermaid-error small py-2 mt-2 mb-0").Build()!;

    internal static string Button(IStyleProvider styles) =>
        new CssBuilder(styles.Button(ButtonVariant.Neutral, Color.Secondary, Size.Small)).AddClass("p4b-mermaid-button").Build()!;
}

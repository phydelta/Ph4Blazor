namespace Phydelta.Ph4Blazor.Integrations.Diagrams;

/// <summary>
/// Global configuration of <see cref="MermaidDiagram"/>: layout engine, extra layout engines loaded by the application, and
/// the Mermaid settings that the diagram text cannot change. It is registered with
/// <c>AddPh4Blazor().AddMermaidDiagrams(o =&gt; …)</c>; without it, the defaults apply.
/// </summary>
/// <remarks>
/// <para><b>Configuration written in the diagram.</b> A diagram can change Mermaid's configuration with a
/// <c>%%{init: …}%%</c> directive or with the <c>config</c> key of its frontmatter. Mermaid itself only protects a few keys
/// (<see cref="MermaidBuiltInSecureKeys"/>); the component also protects <see cref="DefaultSecureKeys"/> (HTML labels,
/// DOMPurify configuration, injected CSS, fonts, log level) plus the ones added to <see cref="SecureKeys"/>. A protected key
/// is ignored at any depth (<c>htmlLabels</c> also covers <c>flowchart.htmlLabels</c>). With
/// <see cref="AllowDiagramConfiguration"/> set to <see langword="false"/>, directives and frontmatter configuration are
/// ignored completely (the frontmatter <c>title</c> is kept). <c>securityLevel</c> is always <c>strict</c>.</para>
/// <para><b>ELK and other layout engines.</b> The package does not include the ELK layout engine (elkjs, EPL-2.0). The
/// application can host it, for example the ESM build of the npm package <c>@mermaid-js/layout-elk</c> (copied with
/// <c>node scripts/actualizar-mermaid-elk.mjs --destino wwwroot/lib/mermaid-layout-elk</c>), and add it to
/// <see cref="LayoutLoaders"/>; then <c>Layout = "elk"</c> (globally or with <see cref="MermaidDiagram.Layout"/>) or
/// <c>layout: elk</c> in a diagram use it. Its license is then the application's to comply with.</para>
/// </remarks>
public sealed class MermaidDiagramOptions
{
    /// <summary>Default layout engine: <c>dagre</c>, Mermaid's classic layout (bundled).</summary>
    public const string DefaultLayout = "dagre";

    /// <summary>
    /// Keys that Mermaid already protects from the configuration written in a diagram (its <c>secure</c> setting):
    /// <c>secure</c>, <c>securityLevel</c>, <c>startOnLoad</c>, <c>maxTextSize</c>, <c>suppressErrorRendering</c> and
    /// <c>maxEdges</c>.
    /// </summary>
    public static IReadOnlyList<string> MermaidBuiltInSecureKeys { get; } =
        ["secure", "securityLevel", "startOnLoad", "maxTextSize", "suppressErrorRendering", "maxEdges"];

    /// <summary>
    /// Keys that the component also protects by default: <c>htmlLabels</c>, <c>dompurifyConfig</c>, <c>themeCSS</c>,
    /// <c>fontFamily</c>, <c>altFontFamily</c> and <c>logLevel</c>. The colors and the font of the theme reach Mermaid
    /// through <c>themeVariables</c> from the component, so a diagram does not need them.
    /// </summary>
    public static IReadOnlyList<string> DefaultSecureKeys { get; } =
        ["htmlLabels", "dompurifyConfig", "themeCSS", "fontFamily", "altFontFamily", "logLevel"];

    /// <summary>
    /// Layout engine of the diagrams that do not choose one (Mermaid's <c>layout</c>): <c>dagre</c> (by default),
    /// <c>layered</c>, or one registered with <see cref="LayoutLoaders"/> such as <c>elk</c>. An unknown name falls back to
    /// <c>dagre</c>. It can be changed for one diagram with <see cref="MermaidDiagram.Layout"/>.
    /// </summary>
    public string Layout { get; set; } = DefaultLayout;

    /// <summary>
    /// Paths of ES modules whose default export is a list of Mermaid layout loaders (what
    /// <c>mermaid.registerLayoutLoaders</c> receives), for example <c>lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js</c>.
    /// Relative to the document base (<c>&lt;base href&gt;</c>) or absolute. They are imported once, before the first
    /// diagram is drawn. Empty by default.
    /// </summary>
    /// <remarks>If a module is on another origin, add it to <c>script-src</c> of the CSP (docs/csp.md).</remarks>
    public IList<string> LayoutLoaders { get; } = [];

    /// <summary>
    /// Whether the diagram text can change Mermaid's configuration with <c>%%{init: …}%%</c> directives and the
    /// <c>config</c> key of the frontmatter (except the protected keys). By default, <see langword="true"/>. With
    /// <see langword="false"/> both are ignored (the frontmatter <c>title</c> is kept): for text that is not trusted, such as
    /// text written by users or agents. It can be changed for one diagram with
    /// <see cref="MermaidDiagram.AllowDiagramConfiguration"/>.
    /// </summary>
    public bool AllowDiagramConfiguration { get; set; } = true;

    /// <summary>
    /// Whether labels are drawn with HTML (<c>foreignObject</c>) instead of SVG text (Mermaid's <c>htmlLabels</c>). By
    /// default, <see langword="false"/>: SVG text. Diagrams cannot change it.
    /// </summary>
    public bool HtmlLabels { get; set; }

    /// <summary>Maximum length of a diagram text (Mermaid's <c>maxTextSize</c>). Without a value, Mermaid's (50,000).</summary>
    public int? MaxTextSize { get; set; }

    /// <summary>Maximum number of edges of a diagram (Mermaid's <c>maxEdges</c>). Without a value, Mermaid's (500).</summary>
    public int? MaxEdges { get; set; }

    /// <summary>
    /// More configuration keys that a diagram cannot change, in addition to <see cref="MermaidBuiltInSecureKeys"/> and
    /// <see cref="DefaultSecureKeys"/> (for example <c>layout</c>, <c>look</c> or <c>themeVariables</c>). Empty by default.
    /// </summary>
    public IList<string> SecureKeys { get; } = [];
}

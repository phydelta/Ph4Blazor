using System.Text.Json.Serialization;

namespace Phydelta.Ph4Blazor.Integrations.Diagrams;

/// <summary>Theme of a <see cref="MermaidDiagram"/>.</summary>
public enum MermaidTheme
{
    /// <summary>
    /// The colors and font of Ph4Blazor's active theme (<c>--p4b-theme-*</c> or <c>--bs-*</c> variables), in light or dark
    /// mode depending on the page's scheme. They can be fine-tuned with <c>--p4b-mermaid-*</c> or
    /// <see cref="MermaidDiagram.ThemeVariables"/>.
    /// </summary>
    Auto,

    /// <summary>Mermaid's <c>default</c> theme.</summary>
    Default,

    /// <summary>Mermaid's <c>neutral</c> theme (gray, for printing).</summary>
    Neutral,

    /// <summary>Mermaid's <c>dark</c> theme.</summary>
    Dark,

    /// <summary>Mermaid's <c>forest</c> theme.</summary>
    Forest,

    /// <summary>Mermaid's <c>base</c> theme, only with <see cref="MermaidDiagram.ThemeVariables"/>.</summary>
    Base,
}

/// <summary>Click (or Enter/Space) on a node of a <see cref="MermaidDiagram"/>.</summary>
public sealed class MermaidNodeClickEventArgs
{
    /// <summary>
    /// Node id in the diagram's text when it can be deduced (<c>A</c> in <c>A[Start]</c> of a flowchart, the name of the class,
    /// state or entity, the id of a task in a Gantt chart); otherwise, <see cref="ElementId"/>.
    /// </summary>
    [JsonPropertyName("nodeId")]
    public string NodeId { get; init; } = "";

    /// <summary>SVG element id of the node, without the diagram's prefix (<c>flowchart-A-0</c>, <c>node_1</c>…).</summary>
    [JsonPropertyName("elementId")]
    public string ElementId { get; init; } = "";

    /// <summary>Visible text of the node.</summary>
    [JsonPropertyName("text")]
    public string Text { get; init; } = "";

    /// <summary>Diagram type according to Mermaid (<c>flowchart-v2</c>, <c>classDiagram</c>, <c>stateDiagram</c>, <c>er</c>…).</summary>
    [JsonPropertyName("diagramType")]
    public string DiagramType { get; init; } = "";
}

/// <summary>Error when validating or drawing the text of a <see cref="MermaidDiagram"/>.</summary>
/// <param name="Message">Mermaid message (in English).</param>
/// <param name="Line">Line of the text (from 1), if Mermaid indicates it.</param>
public sealed record MermaidErrorEventArgs(string Message, int? Line);

/// <summary>Result of a render in the JS module.</summary>
internal sealed class MermaidRenderResult
{
    [JsonPropertyName("ok")]
    public bool Ok { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("line")]
    public int? Line { get; init; }

    [JsonPropertyName("diagramType")]
    public string? DiagramType { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }
}

/// <summary>Mermaid configuration from <see cref="MermaidDiagramOptions"/> and the component, for the JS module.</summary>
internal sealed class MermaidJsConfig
{
    [JsonPropertyName("layout")]
    public string Layout { get; init; } = MermaidDiagramOptions.DefaultLayout;

    [JsonPropertyName("htmlLabels")]
    public bool HtmlLabels { get; init; }

    [JsonPropertyName("maxTextSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxTextSize { get; init; }

    [JsonPropertyName("maxEdges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxEdges { get; init; }

    [JsonPropertyName("secure")]
    public IReadOnlyList<string> Secure { get; init; } = [];

    [JsonPropertyName("allowDiagramConfiguration")]
    public bool AllowDiagramConfiguration { get; init; } = true;

    [JsonPropertyName("layoutLoaders")]
    public IReadOnlyList<string> LayoutLoaders { get; init; } = [];
}

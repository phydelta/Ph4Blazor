using Phydelta.Ph4Blazor;

namespace Microsoft.Extensions.DependencyInjection;

public static class DemoDiagramsServiceCollectionExtensions
{
    /// <summary>
    /// Demo diagrams (#132): the ELK layout engine, which the package does not include (elkjs: EPL-2.0), hosted on the
    /// demo server (<c>wwwroot/lib/mermaid-layout-elk</c>, copied with <c>node scripts/actualizar-mermaid-elk.mjs</c>)
    /// and registered so that <c>Layout="elk"</c> works. The rest, with the default values (dagre and the configuration
    /// safe). Same registration on the server and on the client.
    /// </summary>
    public static IPh4BlazorBuilder AddDemoDiagrams(this IPh4BlazorBuilder builder) =>
        builder.AddMermaidDiagrams(o => o.LayoutLoaders.Add("lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js"));
}

using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Integrations.Diagrams;

// In the DI namespace, like AddPh4Blazor, so no extra usings are needed.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration of the global configuration of <see cref="MermaidDiagram"/>.</summary>
public static class MermaidDiagramBuilderExtensions
{
    /// <summary>
    /// Configures <see cref="MermaidDiagramOptions"/>: layout engine, layout engines hosted by the application (such as ELK)
    /// and the configuration that diagrams cannot change. Optional: without it, the defaults apply. Calling it several times
    /// accumulates the configurations.
    /// </summary>
    /// <param name="builder">The one returned by <c>AddPh4Blazor()</c>.</param>
    /// <param name="configure">Options configuration.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddPh4Blazor()
    ///     .AddBootstrapTheme() // or the theme you use
    ///     .AddMermaidDiagrams(o =&gt;
    ///     {
    ///         // ELK hosted by the application (EPL-2.0: not included in the package).
    ///         o.LayoutLoaders.Add("lib/mermaid-layout-elk/mermaid-layout-elk.esm.min.js");
    ///         o.Layout = "elk";
    ///         // Text written by users: ignore %%{init}%% directives and frontmatter configuration.
    ///         o.AllowDiagramConfiguration = false;
    ///     });
    /// </code>
    /// </example>
    public static IPh4BlazorBuilder AddMermaidDiagrams(this IPh4BlazorBuilder builder, Action<MermaidDiagramOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddOptions<MermaidDiagramOptions>();
        if (configure is not null)
        {
            builder.Services.Configure(configure);
        }

        return builder;
    }
}

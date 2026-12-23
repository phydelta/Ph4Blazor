using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Integrations.Editor;

// In the DI namespace, like AddPh4Blazor, so no extra usings are needed.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration of the TinyMCE integration (<see cref="TinyMceEditor"/>).</summary>
public static class TinyMceEditorBuilderExtensions
{
    /// <summary>
    /// Configures <see cref="TinyMceEditorOptions"/>: TinyMCE path, license (<c>license_key</c>) and available languages.
    /// Calling it several times accumulates the configurations.
    /// </summary>
    /// <param name="builder">The one returned by <c>AddPh4Blazor()</c>.</param>
    /// <param name="configure">Options configuration.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddPh4Blazor()
    ///     .AddBootstrapTheme() // or the theme you use
    ///     .AddTinyMceEditor(o =&gt;
    ///     {
    ///         o.ScriptPath = "lib/tinymce/tinymce.min.js"; // self-hosted, no CDN
    ///         o.LicenseKey = "gpl";                        // or the commercial key
    ///         o.Languages.Add("es");
    ///     });
    /// </code>
    /// </example>
    public static IPh4BlazorBuilder AddTinyMceEditor(this IPh4BlazorBuilder builder, Action<TinyMceEditorOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddOptions<TinyMceEditorOptions>();
        if (configure is not null)
        {
            builder.Services.Configure(configure);
        }

        return builder;
    }
}

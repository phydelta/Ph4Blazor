using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

// In the DI namespace, like AddPh4Blazor, so that it is available without additional usings.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration of the Bootstrap theme.</summary>
public static class BootstrapThemeBuilderExtensions
{
    /// <summary>
    /// Uses the Bootstrap 5.3 theme: replaces the style provider (also one registered earlier by another theme) with
    /// <see cref="Bootstrap5StyleProvider"/>, and registers <see cref="BootstrapThemeOptions"/> (read by <see cref="ThemeHead"/>).
    /// <code>
    /// builder.Services.AddPh4Blazor()
    ///     .AddBootstrapTheme(o =&gt; o.Minified = false);
    /// </code>
    /// In a Blazor Web App with WebAssembly or Auto, call it also in the client's <c>Program.cs</c> so that the interactive
    /// components use the same provider.
    /// </summary>
    /// <remarks>
    /// The provider is the core's, unchanged: <see cref="Bootstrap5StyleProvider"/> already emits Bootstrap classes and, for
    /// Ph4Blazor's extensions, the ones covered by <c>ph4blazor-compat.css</c> (<c>btn-subtle-*</c>, <c>p4b-badge-soft-*</c>,
    /// <c>theme-control-toggle</c>…).
    /// </remarks>
    /// <param name="builder">Builder returned by <c>AddPh4Blazor</c>.</param>
    /// <param name="configure">Optional configuration of <see cref="BootstrapThemeOptions"/>.</param>
    public static IPh4BlazorBuilder AddBootstrapTheme(
        this IPh4BlazorBuilder builder,
        Action<BootstrapThemeOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddOptions<BootstrapThemeOptions>();
        if (configure is not null)
        {
            builder.Services.Configure(configure);
        }

        return builder.UseStyleProvider<Bootstrap5StyleProvider>();
    }
}

using Phydelta.Ph4Blazor;
using Phydelta.Ph4Blazor.Themes.Phoenix;

// In the DI namespace, like AddPh4Blazor, so that it is available without additional usings.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registration of the Phoenix theme.</summary>
public static class PhoenixThemeBuilderExtensions
{
    /// <summary>
    /// Uses the Phoenix theme: replaces the class provider with <see cref="PhoenixStyleProvider"/> and registers
    /// <see cref="PhoenixThemeOptions"/> (read by <see cref="ThemeHead"/>).
    /// <code>
    /// builder.Services.AddPh4Blazor()
    ///     .AddPhoenixTheme(o =&gt; o.Font = PhoenixFont.GoogleFonts);
    /// </code>
    /// In a Blazor Web App with WebAssembly or Auto, call it also in the client's <c>Program.cs</c> so that
    /// the interactive components use the same provider.
    /// </summary>
    /// <param name="builder">Builder returned by <c>AddPh4Blazor</c>.</param>
    /// <param name="configure">Optional configuration of <see cref="PhoenixThemeOptions"/>.</param>
    public static IPh4BlazorBuilder AddPhoenixTheme(
        this IPh4BlazorBuilder builder,
        Action<PhoenixThemeOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddOptions<PhoenixThemeOptions>();
        if (configure is not null)
        {
            builder.Services.Configure(configure);
        }

        return builder.UseStyleProvider<PhoenixStyleProvider>();
    }
}


namespace Phydelta.Ph4Blazor.Themes.Phoenix;

/// <summary>Phoenix theme options, configured with <c>AddPhoenixTheme(o =&gt; …)</c>.</summary>
/// <remarks>
/// They are used by <see cref="ThemeHead"/>, which is rendered on the server (<c>App.razor</c>): in a Blazor Web App
/// it is enough to configure them in the server's <c>Program.cs</c>, although configuring them also in the client's
/// WebAssembly does no harm.
/// </remarks>
public sealed class PhoenixThemeOptions
{
    /// <summary>Source of the Nunito Sans font. By default, <see cref="PhoenixFont.SelfHosted"/>.</summary>
    public PhoenixFont Font { get; set; } = PhoenixFont.SelfHosted;

    /// <summary>
    /// Uses the minified stylesheets (<c>phoenix.min.css</c>). With <see langword="false"/>, the expanded ones
    /// (<c>phoenix.css</c>), useful for debugging styles. By default, <see langword="true"/>.
    /// </summary>
    public bool Minified { get; set; } = true;
}

/// <summary>Source of the theme's font (Nunito Sans).</summary>
public enum PhoenixFont
{
    /// <summary>
    /// Self-hosted in the package (variable <c>woff2</c>, SIL OFL 1.1 license): no third-party requests. By
    /// defecto.
    /// </summary>
    SelfHosted,

    /// <summary>Google Fonts (pesos 300–900).</summary>
    GoogleFonts,

    /// <summary>Links no font: the application provides its own (or the system's is used).</summary>
    None,
}

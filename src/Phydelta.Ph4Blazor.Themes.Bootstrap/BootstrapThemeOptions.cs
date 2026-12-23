namespace Phydelta.Ph4Blazor.Themes.Bootstrap;

/// <summary>Bootstrap theme options, configured with <c>AddBootstrapTheme(o =&gt; …)</c>.</summary>
/// <remarks>
/// <para>They are used by <see cref="ThemeHead"/>, which is rendered on the server (<c>App.razor</c>): in a Blazor Web App
/// it is enough to configure them in the server's <c>Program.cs</c>, although configuring them also in the WebAssembly
/// client's does no harm.</para>
/// <para>There is no font option: Bootstrap uses the system font stack (<c>system-ui</c>, "Segoe UI", Roboto…) and the
/// package does not bring any font. For another font, link it in <c>App.razor</c> and change <c>--bs-body-font-family</c>
/// in your CSS.</para>
/// </remarks>
public sealed class BootstrapThemeOptions
{
    /// <summary>
    /// Uses the minified stylesheets (<c>bootstrap.min.css</c>). With <see langword="false"/>, the expanded ones
    /// (<c>bootstrap.css</c>), useful for debugging styles. By default, <see langword="true"/>.
    /// </summary>
    /// <remarks>It does not affect <c>ph4blazor-compat.css</c>, which is small and only exists unminified.</remarks>
    public bool Minified { get; set; } = true;

    /// <summary>
    /// Also links <c>ph4blazor-compat.css</c>, the layer that styles, with <c>--bs-*</c> variables, the Ph4Blazor extensions
    /// that the components emit (<c>btn-subtle-*</c>, <c>p4b-badge-soft-*</c>, avatars, navbars, theme switch…). By default,
    /// <see langword="true"/>. Turn it off only if you provide your own version of those styles.
    /// </summary>
    public bool IncludeCompat { get; set; } = true;
}

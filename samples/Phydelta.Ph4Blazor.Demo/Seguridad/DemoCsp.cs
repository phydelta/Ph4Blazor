using System.Security.Cryptography;

namespace Phydelta.Ph4Blazor.Demo.Seguridad;

/// <summary>
/// "Strict CSP" mode of the demo (issue #75, <c>docs/csp.md</c>): with <c>"Demo": { "StrictCsp": true }</c> (or
/// <c>Demo__StrictCsp=true</c>) every response carries the recommended <c>Content-Security-Policy</c> header for
/// Ph4Blazor, with a new <c>nonce</c> per request that <c>App.razor</c> passes to <c>ThemeHead</c> (the theme
/// script) and to <c>ImportMap</c>, and publishes it in <c>&lt;meta property="csp-nonce"&gt;</c> for the CodeMirror styles
/// (<c>CodeEditor</c>, #68). <c>"CspStyleAttributes": false</c> also removes <c>style-src-attr 'unsafe-inline'</c>
/// to see which <c>style</c> attributes remain (the demo's own and the library's continuous values).
/// </summary>
public static class DemoCsp
{
    /// <summary>Key of the request's nonce in <see cref="HttpContext.Items"/>.</summary>
    public const string NonceKey = "p4b-demo-csp-nonce";

    /// <summary>Enables the strict CSP mode.</summary>
    public const string EnabledSetting = "Demo:StrictCsp";

    /// <summary>
    /// With the mode active, whether <c>style-src-attr 'unsafe-inline'</c> is allowed (by default yes, as in the
    /// recommended CSP).
    /// </summary>
    public const string StyleAttributesSetting = "Demo:CspStyleAttributes";

    /// <summary>
    /// Tile servers of the demo's maps (<c>/mapas</c>, #37): OpenStreetMap and CARTO. A <c>LeafletMap</c>
    /// needs the <c>img-src</c> to allow the server of its layer (<c>docs/csp.md</c>).
    /// </summary>
    public const string TileServers = "https://tile.openstreetmap.org https://*.basemaps.cartocdn.com";

    /// <summary>
    /// Recommended policy (<c>docs/csp.md</c>) with the request's <paramref name="nonce"/>.
    /// </summary>
    /// <param name="nonce">Nonce of the request.</param>
    /// <param name="styleAttributes">Whether <c>style-src-attr 'unsafe-inline'</c> is allowed.</param>
    public static string Policy(string nonce, bool styleAttributes) =>
        "default-src 'self'; "
        + $"script-src 'self' 'nonce-{nonce}' 'wasm-unsafe-eval'; "
        // The nonce in style-src authorizes the <style> that CodeMirror injects (CodeEditor, #68); it does not allow style attributes.
        + $"style-src 'self' 'nonce-{nonce}'; "
        + (styleAttributes ? "style-src-attr 'unsafe-inline'; " : "")
        + $"img-src 'self' data: {TileServers}; "
        + "font-src 'self'; "
        + "connect-src 'self'; "
        + "object-src 'none'; "
        + "base-uri 'self'; "
        + "form-action 'self'; "
        + "frame-ancestors 'none'";

    /// <summary>Nonce of the request, or <see langword="null"/> if the strict CSP mode is not active.</summary>
    public static string? GetNonce(HttpContext? context) =>
        context?.Items.TryGetValue(NonceKey, out var nonce) == true ? nonce as string : null;

    /// <summary>
    /// Strict CSP mode middleware: if <see cref="EnabledSetting"/> is <see langword="true"/>, it generates the nonce and
    /// adds the header to each response. Without it, it does nothing.
    /// </summary>
    public static IApplicationBuilder UseDemoCsp(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (!app.Configuration.GetValue<bool>(EnabledSetting))
        {
            return app;
        }

        var styleAttributes = app.Configuration.GetValue(StyleAttributesSetting, defaultValue: true);
        return app.Use(async (context, next) =>
        {
            // Hexadecimal (128 bits): valid as a nonce and without characters that Razor encodes in the attribute (+, /, =).
            var nonce = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
            context.Items[NonceKey] = nonce;
            context.Response.Headers.ContentSecurityPolicy = Policy(nonce, styleAttributes);
            await next(context);
        });
    }
}

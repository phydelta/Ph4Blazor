using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Demo.Seguridad;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>The demo with the strict CSP mode (<c>Demo:StrictCsp</c>, #75).</summary>
public sealed class DemoCspFactory : DemoFactory
{
    public DemoCspFactory() => Configuracion = new Dictionary<string, string?> { [DemoCsp.EnabledSetting] = "true" };
}

/// <summary>
/// Strict CSP mode of the demo (issue #75, <c>docs/csp.md</c>): <c>Content-Security-Policy</c> header with a nonce
/// new per request, carried by the theme script (<c>ThemeInitScript</c>) and the import map, and no other
/// inline script. Without a browser: it runs in the CI (the E2E tests check the violations in the browser).
/// </summary>
public sealed partial class CspHttpTests(DemoCspFactory factory) : IClassFixture<DemoCspFactory>
{
    [Theory]
    [InlineData("?modo=ssr")]
    [InlineData("?modo=server")]
    [InlineData("?modo=wasm")]
    [InlineData("?modo=auto")]
    public async Task Page_StrictCspMode_HeaderWithNonceAndInlineScriptsWithSameNonce(string query)
    {
        using var client = factory.CreateClient();

        using var respuesta = await client.GetAsync(new Uri("tema" + query, UriKind.Relative), TestContext.Current.CancellationToken);
        var html = await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        var cabecera = Politica(respuesta);
        var nonce = NonceDeLaCabecera().Match(cabecera).Groups[1].Value;
        Assert.NotEmpty(nonce);
        Assert.Equal(DemoCsp.Policy(nonce, styleAttributes: true), cabecera);
        // All <script> without src (the theme's and the importmap) carry the nonce; the others are files of the origin.
        var inline = ScriptInline().Matches(html).Select(m => System.Net.WebUtility.HtmlDecode(m.Value)).ToList();
        Assert.Equal(2, inline.Count);
        Assert.All(inline, s => Assert.Contains($"nonce=\"{nonce}\"", s, StringComparison.Ordinal));
        Assert.Contains("type=\"importmap\"", string.Join('\n', inline), StringComparison.Ordinal);
        // No inline on*="…" handler.
        Assert.DoesNotMatch(ManejadorInline(), html);
    }

    [Fact]
    public async Task Page_StrictCspMode_NonceChangesEachRequest()
    {
        using var client = factory.CreateClient();

        using var una = await client.GetAsync(new Uri("", UriKind.Relative), TestContext.Current.CancellationToken);
        using var otra = await client.GetAsync(new Uri("", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.NotEqual(Politica(una), Politica(otra));
    }

    [Fact]
    public void Policy_WithoutStyleAttributes_DisallowsStyleSrcAttr()
    {
        var politica = DemoCsp.Policy("abc", styleAttributes: false);

        Assert.DoesNotContain("style-src-attr", politica, StringComparison.Ordinal);
        Assert.Contains("style-src 'self' 'nonce-abc';", politica, StringComparison.Ordinal);
        Assert.Contains("script-src 'self' 'nonce-abc' 'wasm-unsafe-eval';", politica, StringComparison.Ordinal);
        Assert.Contains($"img-src 'self' data: {DemoCsp.TileServers};", politica, StringComparison.Ordinal);
    }

    // Blazor also adds its own header with frame-ancestors 'self' (Server mode): the browser applies both.
    internal static string Politica(HttpResponseMessage respuesta) =>
        Assert.Single(respuesta.Headers.GetValues("Content-Security-Policy"), v => v.StartsWith("default-src", StringComparison.Ordinal));

    [GeneratedRegex(@"'nonce-([^']+)'")]
    private static partial Regex NonceDeLaCabecera();

    [GeneratedRegex(@"<script(?![^>]*\ssrc=)[^>]*>")]
    private static partial Regex ScriptInline();

    [GeneratedRegex(@"<[a-zA-Z][^>]*\son[a-z]+=""")]
    private static partial Regex ManejadorInline();
}

/// <summary>Without the strict CSP mode (the default) the demo adds neither the header nor nonces.</summary>
public sealed class WithoutCspHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    [Fact]
    public async Task Page_WithoutCspMode_NoHeaderOrNonce()
    {
        using var client = factory.CreateClient();

        using var respuesta = await client.GetAsync(new Uri("tema", UriKind.Relative), TestContext.Current.CancellationToken);
        var html = await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // Only the one Blazor adds (frame-ancestors 'self'), not the demo's.
        Assert.DoesNotContain(
            respuesta.Headers.TryGetValues("Content-Security-Policy", out var valores) ? valores : [],
            v => v.Contains("default-src", StringComparison.Ordinal));
        Assert.DoesNotContain("nonce=", html, StringComparison.Ordinal);
    }
}

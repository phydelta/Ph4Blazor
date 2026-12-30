using System.Collections.Concurrent;
using Microsoft.Playwright;

namespace Phydelta.Ph4Blazor.Demo.Tests.E2E;

/// <summary>
/// Fonts of the Editorial typography in a browser (#26): the italic of Literata is only downloaded when the page has italic
/// text in that font, it comes from the application and it replaces the synthesized slant. Skipped if there is no browser.
/// </summary>
public sealed class TypographyE2ETests(NavegadorFixture fixture) : IClassFixture<NavegadorFixture>
{
    // The theme page always has a sample with upright Literata.
    private const string Ruta = "tema?modo=ssr";

    [Fact]
    public async Task Literata_Italic_DownloadedOnlyWithItalicText()
    {
        Assert.SkipWhen(fixture.MotivoParaSaltar is not null, fixture.MotivoParaSaltar ?? "");
        await using var contexto = await fixture.Navegador.NewContextAsync(new() { BaseURL = fixture.UrlBase.ToString() });
        var pagina = await contexto.NewPageAsync();
        var fuentes = new ConcurrentQueue<string>();
        pagina.Request += (_, r) =>
        {
            if (r.ResourceType == "font")
            {
                fuentes.Enqueue(r.Url);
            }
        };

        await pagina.GotoAsync(Ruta, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await pagina.EvaluateAsync("() => document.fonts.ready.then(() => true)");
        Assert.Contains(fuentes, u => u.Contains("literata-latin-wght-normal", StringComparison.Ordinal));
        Assert.DoesNotContain(fuentes, u => u.Contains("italic", StringComparison.Ordinal));

        // Regular and bold italic text: both use the italic face (variable, one file).
        var caras = await pagina.EvaluateAsync<string[]>("""
            async () => {
              const p = document.createElement('p');
              p.style.fontFamily = '"P4b Literata"';
              p.innerHTML = '<em>Regular italic</em> <strong><em>Bold italic</em></strong>';
              document.body.append(p);
              p.getBoundingClientRect();
              await document.fonts.ready;
              const used = [];
              for (const weight of [400, 700]) {
                const faces = await document.fonts.load(`italic ${weight} 16px "P4b Literata"`, 'a');
                used.push(...faces.map(f => `${weight} ${f.style} ${f.status}`));
              }
              return used;
            }
            """);

        Assert.Equal(["400 italic loaded", "700 italic loaded"], caras);
        var cursiva = Assert.Single(fuentes, u => u.Contains("italic", StringComparison.Ordinal));
        Assert.StartsWith(fixture.UrlBase.ToString(), cursiva, StringComparison.Ordinal);
        Assert.Contains("literata-latin-wght-italic", cursiva, StringComparison.Ordinal);
    }
}

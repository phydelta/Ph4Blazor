using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Themes.Bootstrap;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>The cards of <c>/tema</c> paint each palette with fixed colors: they must be the ones of the package.</summary>
public sealed partial class ThemePageTests
{
    private static readonly (string Muestra, string Token)[] Colores =
        [("fondo", "body-bg"), ("texto", "body-color"), ("primary", "primary"), ("success", "success"), ("warning", "warning"), ("danger", "danger")];

    /// <summary>Palettes of the package.</summary>
    public static TheoryData<string> Paletas() => [.. BootstrapPalettes.All.Select(p => p.Name)];

    [Theory]
    [MemberData(nameof(Paletas))]
    public void Card_Colors_AreThoseOfThePalette(string paleta)
    {
        var raiz = RaizDelRepositorio();
        var pagina = File.ReadAllText(Path.Join(raiz, "samples", "Phydelta.Ph4Blazor.Demo.Client", "Pages", "Tema.razor.css"));
        var hoja = File.ReadAllText(Path.Join(raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "palettes", paleta + ".css"));
        // The palette has two blocks: light and dark.
        var bloques = Bloque().Matches(hoja).Select(m => m.Value).ToArray();
        Assert.Equal(2, bloques.Length);

        foreach (var (modo, bloque) in new[] { ("claro", bloques[0]), ("oscuro", bloques[1]) })
        {
            var inicio = pagina.IndexOf($".tema-paleta-{paleta} .tema-modo-{modo} {{", StringComparison.Ordinal);
            Assert.True(inicio >= 0, $"{paleta} ({modo}) has no colors in Tema.razor.css.");
            var tarjeta = Bloque().Match(pagina, inicio).Value;
            Assert.All(Colores, c => Assert.Equal(Valor(bloque, "--p4b-theme-" + c.Token), Valor(tarjeta, "--" + c.Muestra)));
        }
    }

    private static string Valor(string bloque, string variable)
    {
        var valor = Regex.Match(bloque, $@"(?<![\w-]){variable}:\s*([^;]+);").Groups[1].Value;
        Assert.NotEmpty(valor);
        return valor;
    }

    [GeneratedRegex(@"\{[^{}]*\}")]
    private static partial Regex Bloque();

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("Ph4Blazor.slnx not found.");
    }
}

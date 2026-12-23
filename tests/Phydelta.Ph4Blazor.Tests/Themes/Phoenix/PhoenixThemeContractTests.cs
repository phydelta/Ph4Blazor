using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

/// <summary>
/// Contract of the Phoenix theme (#119): the theme's own classes (those Bootstrap does not ship) and the custom properties
/// <c>--phoenix-*</c> used by the provider, the library, the demo and the tests must be in <c>phoenix.css</c>.
/// The lists (<c>ContratoDelTemaPhoenix.*.txt</c>, next to this file) come from the #119 inventory; if a component
/// or the demo starts using another class of the theme, it is added to the list.
/// </summary>
public partial class PhoenixThemeContractTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    private static readonly string HojaCompilada =
        Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }

    private static string[] Lista(string nombre) =>
        File.ReadAllLines(Path.Combine(Raiz, "tests", "Phydelta.Ph4Blazor.Tests", "Themes", "Phoenix", $"ContratoDelTemaPhoenix.{nombre}.txt"))
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .ToArray();

    private static string Css() => Comentario().Replace(File.ReadAllText(HojaCompilada), "");

    [Fact]
    public void CompiledSheet_DefinesContractClasses()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");
        var css = Css();
        var definidas = Selector().Matches(css)
            .SelectMany(m => ClaseEnSelector().Matches(m.Groups[1].Value).Select(c => c.Groups[1].Value))
            .ToHashSet(StringComparer.Ordinal);

        var faltan = Lista("Clases").Where(c => !definidas.Contains(c)).ToArray();

        Assert.True(faltan.Length == 0, $"Faltan en phoenix.css: {string.Join(' ', faltan)}");
    }

    [Fact]
    public void CompiledSheet_DeclaresContractVariables()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");
        var declaradas = Declaracion().Matches(Css()).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        var faltan = Lista("Variables").Where(v => !declaradas.Contains(v)).ToArray();

        Assert.True(faltan.Length == 0, $"Faltan en phoenix.css: {string.Join(' ', faltan)}");
    }

    [Fact]
    public void CompiledSheet_UsesOnlyVariablesWithThemePrefix()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");

        // Bootstrap writes --bs-position by hand (dropdowns); the rest of the sheet uses the theme prefix.
        var ajenas = Declaracion().Matches(Css()).Select(m => m.Groups[1].Value)
            .Where(v => v.StartsWith("--bs-", StringComparison.Ordinal) && v != "--bs-position")
            .Distinct()
            .ToArray();

        Assert.Empty(ajenas);
    }

    [Fact]
    public void OwnScss_WithoutPhysicalProperties()
    {
        var estilos = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "Styles");
        var ficheros = Directory.GetFiles(estilos, "*.scss", SearchOption.AllDirectories);

        Assert.NotEmpty(ficheros);
        foreach (var fichero in ficheros)
        {
            var scss = ComentarioDeLinea().Replace(Comentario().Replace(File.ReadAllText(fichero), ""), "");

            Assert.True(!PropiedadFisica().IsMatch(scss), $"{Path.GetRelativePath(estilos, fichero)} usa propiedades físicas.");
        }
    }

    [GeneratedRegex(@"([^{}]+)\{")]
    private static partial Regex Selector();

    [GeneratedRegex(@"\.(-?[_a-zA-Z][\w-]*)")]
    private static partial Regex ClaseEnSelector();

    [GeneratedRegex(@"(--[\w-]+)\s*:")]
    private static partial Regex Declaracion();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|border-(?:top|bottom)-(?:left|right)-radius|left|right)\s*:|(?<![-\w])(?:text-align|float)\s*:\s*(?:left|right)\b")]
    private static partial Regex PropiedadFisica();

    [GeneratedRegex(@"//[^\n]*")]
    private static partial Regex ComentarioDeLinea();
}

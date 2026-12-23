using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Demo.Client.Layout;
using Phydelta.Ph4Blazor.Demo.Client.Pages.Guia;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The demo documents the whole library (#38): each example shows its code (a <c>Codigo*</c> constant, which checks
/// <see cref="DemoSnippetsTests"/>) and each public component has its parameter table on some page.
/// </summary>
public partial class DocumentationCoverageTests
{
    private static readonly string Paginas =
        Path.Combine(RaizDelRepositorio(), "samples", "Phydelta.Ph4Blazor.Demo.Client", "Pages");

    private static IEnumerable<(string Ruta, string Texto)> Razor() =>
        Directory.EnumerateFiles(Paginas, "*.razor", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .Select(r => (Path.GetRelativePath(Paginas, r), File.ReadAllText(r)));

    [Fact]
    public void Examples_ShowTheirCodeWithAConstant()
    {
        var sinCodigo =
            from pagina in Razor()
            from Match ejemplo in EtiquetaEjemplo().Matches(pagina.Texto)
            where !CodigoConstante().IsMatch(ejemplo.Value)
            select $"{pagina.Ruta}:{Linea(pagina.Texto, ejemplo.Index)}";

        Faltan(sinCodigo);
    }

    [Fact]
    public void Pages_WithoutHandWrittenCodeBlocks()
    {
        // Code is shown with Ejemplo or BloqueDeCodigo (copyable and checked), not with a hand-written <pre><code> in the
        // markup. The @code does not count: its strings are data (the HTML document that Prose renders, for example).
        var aMano =
            from pagina in Razor()
            from Match pre in PreCode().Matches(Marcado(pagina.Texto))
            select $"{pagina.Ruta}:{Linea(pagina.Texto, pre.Index)}";

        Faltan(aMano);
    }

    [Fact]
    public void Components_HaveParameterTable()
    {
        var documentados = Razor()
            .SelectMany(p => TablaDeParametros().Matches(p.Texto))
            .Select(m => m.Groups[1].Value)
            .ToHashSet(StringComparer.Ordinal);

        var sinTabla = EnsambladosDeLaLibreria.Componentes
            .Select(t => t.IsGenericType ? t.Name[..t.Name.IndexOf('`', StringComparison.Ordinal)] : t.Name)
            .Distinct()
            .Where(nombre => !documentados.Contains(nombre))
            .Order(StringComparer.Ordinal);

        Faltan(sinTabla);
    }

    [Fact]
    public void Components_HaveRowInRenderModeCompatibility()
    {
        var conFila = Compatibilidad.Grupos
            .SelectMany(g => g.Filas)
            .SelectMany(f => f.Componentes)
            .ToHashSet(StringComparer.Ordinal);

        var sinFila = EnsambladosDeLaLibreria.Componentes
            .Select(t => t.IsGenericType ? t.Name[..t.Name.IndexOf('`', StringComparison.Ordinal)] : t.Name)
            .Distinct()
            .Where(nombre => !conFila.Contains(nombre))
            .Order(StringComparer.Ordinal);

        Faltan(sinFila);
    }

    [Fact]
    public void Compatibility_NamesOnlyLibraryTypes()
    {
        var tipos = EnsambladosDeLaLibreria.Libreria
            .SelectMany(a => a.GetExportedTypes())
            .Select(t => t.IsGenericType ? t.Name[..t.Name.IndexOf('`', StringComparison.Ordinal)] : t.Name)
            .ToHashSet(StringComparer.Ordinal);

        Faltan(Compatibilidad.Grupos
            .SelectMany(g => g.Filas)
            .SelectMany(f => f.Componentes)
            .Where(nombre => !tipos.Contains(nombre)));
    }

    [Fact]
    public void Compatibility_LinksToExistingPages()
    {
        var rutas = Http.PaginasDeLaDemo.Rutas.ToHashSet(StringComparer.Ordinal);

        Faltan(Compatibilidad.Grupos
            .SelectMany(g => g.Filas)
            .Select(f => f.Pagina)
            .Distinct()
            .Where(pagina => !rutas.Contains(pagina)));
    }

    [Fact]
    public void Menus_LinkToExistingPages()
    {
        var rutas = Http.PaginasDeLaDemo.Rutas.ToHashSet(StringComparer.Ordinal);

        Faltan(new[] { DemoMenu.Menu, DemoMenu.TopMenu }
            .SelectMany(m => m.Descendants().Concat(m.Sections.SelectMany(s => s.Items)))
            .Select(i => i.Href)
            .OfType<string>()
            .Distinct()
            .Where(href => !rutas.Contains(href)));
    }

    private static void Faltan(IEnumerable<string> faltan)
    {
        var lista = faltan.ToList();
        Assert.True(lista.Count == 0, $"{lista.Count}:\n{string.Join('\n', lista)}");
    }

    private static string Marcado(string razor)
    {
        var code = razor.IndexOf("\n@code {", StringComparison.Ordinal);
        return code < 0 ? razor : razor[..code];
    }

    private static int Linea(string texto, int indice) => texto.AsSpan(0, indice).Count('\n') + 1;

    // The opening tag of <Ejemplo …> (attribute values can contain '>').
    [GeneratedRegex("""<Ejemplo\b(?:[^>"]|"[^"]*")*>""")]
    private static partial Regex EtiquetaEjemplo();

    [GeneratedRegex("""\bCodigo="@Codigo\w*"(?=[\s/>])""")]
    private static partial Regex CodigoConstante();

    [GeneratedRegex(@"<pre\b[^>]*>\s*<code\b")]
    private static partial Regex PreCode();

    // <TablaDeParametros Tipo="typeof(Button)" …> or typeof(DataTable<>) / typeof(Ns.ThemeHead).
    [GeneratedRegex("""<TablaDeParametros\s[^>]*Tipo="typeof\((?:[\w.]+\.)?(\w+)(?:<,*>)?\)""")]
    private static partial Regex TablaDeParametros();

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
}

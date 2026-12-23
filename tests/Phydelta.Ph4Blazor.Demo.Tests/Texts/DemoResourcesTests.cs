using System.Text.RegularExpressions;
using System.Xml.Linq;
using Phydelta.Ph4Blazor.Demo.Client.Layout;

namespace Phydelta.Ph4Blazor.Demo.Tests.Texts;

/// <summary>
/// The demo's own resources (#82, ADR-018): each neutral <c>.resx</c> (English) has its translations with the same
/// keys and placeholders, the markup of the texts is the allowed one and the keys that the components use (<c>T["…"]</c>,
/// <c>T.Html("…")</c>, <c>T.Plural("…")</c>; also another <c>TextosLocales</c> whose name starts with <c>T</c>) exist
/// in their resources. It reads the repository files: it does not need to start the demo.
/// </summary>
public sealed partial class DemoResourcesTests
{
    /// <summary>Cultures with a translation of the demo besides neutral English.</summary>
    private static readonly string[] Culturas = ["es"];

    /// <summary>Tags that a text rendered with <c>TextosLocales.Html</c> may carry.</summary>
    private static readonly HashSet<string> EtiquetasAdmitidas = ["code", "strong", "em", "a", "kbd"];

    [GeneratedRegex(@"\{(\d+)(?:[,:][^}]*)?\}")]
    private static partial Regex Huecos();

    [GeneratedRegex(@"<\s*(/?)\s*([a-zA-Z][a-zA-Z0-9]*)([^>]*)>")]
    private static partial Regex Etiquetas();

    [GeneratedRegex(@"\bT\w*\[""([^""]+)""|\bT\.Html\(""([^""]+)""|\bT\.Plural\(""([^""]+)""")]
    private static partial Regex UsosDeClaves();

    private static readonly string Demo = Path.Combine(RaizDelRepositorio(), "samples");

    public static TheoryData<string> RecursosNeutros()
    {
        var datos = new TheoryData<string>();
        foreach (var ruta in RecursosNeutrosDeLaDemo())
        {
            datos.Add(Path.GetRelativePath(Demo, ruta));
        }
        return datos;
    }

    [Fact]
    public void Resources_DemoHasOwnResources()
    {
        Assert.Contains(RecursosNeutrosDeLaDemo(), r => r.EndsWith("Localizacion.resx", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(RecursosNeutros))]
    public void Resources_EachCulture_HasSameKeysAndGaps(string recurso)
    {
        var neutro = Leer(Path.Combine(Demo, recurso));

        foreach (var cultura in Culturas)
        {
            var ruta = RutaDeLaCultura(Path.Combine(Demo, recurso), cultura);
            Assert.True(File.Exists(ruta), $"Falta {Path.GetFileName(ruta)}.");
            var traducido = Leer(ruta);

            Assert.Equal(neutro.Keys.Order(StringComparer.Ordinal), traducido.Keys.Order(StringComparer.Ordinal));
            foreach (var (clave, texto) in neutro)
            {
                Assert.True(HuecosDe(texto).SetEquals(HuecosDe(traducido[clave])),
                    $"{recurso} [{cultura}] {clave}: huecos distintos («{texto}» / «{traducido[clave]}»).");
                Assert.True(EtiquetasDe(texto).SequenceEqual(EtiquetasDe(traducido[clave])),
                    $"{recurso} [{cultura}] {clave}: marcado distinto.");
                Assert.False(string.IsNullOrWhiteSpace(traducido[clave]), $"{recurso} [{cultura}] {clave}: vacío.");
            }
        }
    }

    [Theory]
    [MemberData(nameof(RecursosNeutros))]
    public void Resources_EachText_NotEmptyAndValidCompositeFormat(string recurso)
    {
        var argumentos = Enumerable.Range(0, 10).Select(i => (object?)i).ToArray();
        foreach (var ruta in new[] { Path.Combine(Demo, recurso) }.Concat(Culturas.Select(c => RutaDeLaCultura(Path.Combine(Demo, recurso), c))))
        {
            foreach (var (clave, texto) in Leer(ruta))
            {
                Assert.False(string.IsNullOrWhiteSpace(texto), $"{Path.GetFileName(ruta)} {clave}: vacío.");
                // A literal brace has to be doubled ({{): T.Html, T[clave, args] and T.Plural always format.
                var excepcion = Record.Exception(() => string.Format(System.Globalization.CultureInfo.InvariantCulture, texto, argumentos));
                Assert.True(excepcion is null, $"{Path.GetFileName(ruta)} {clave}: formato no válido ({excepcion?.Message}).");
            }
        }
    }

    [Fact]
    public void SampleData_NotificationMessages_AreKeysOfTheirResources()
    {
        var claves = Leer(Path.Combine(Demo, "Phydelta.Ph4Blazor.Demo.Client", "Layout", "TextosDeLaBarraSuperior.resx")).Keys;

        Assert.All(DemoBarraSuperior.Notificaciones("avatar.png"), n => Assert.Contains(n.Message!, claves));
    }

    [Fact]
    public void SampleData_MenuTitles_AreKeysOfTheirResources()
    {
        var claves = Leer(Path.Combine(Demo, "Phydelta.Ph4Blazor.Demo.Client", "Layout", "TextosDelMenu.resx")).Keys.ToHashSet(StringComparer.Ordinal);

        foreach (var menu in new[] { DemoMenu.Menu, DemoMenu.TopMenu })
        {
            Assert.All(menu.Sections.Where(s => s.Label is not null), s => Assert.Contains(s.Label!, claves));
            Assert.All(menu.Descendants().Concat(menu.Sections.SelectMany(s => s.Items)), i => Assert.Contains(i.Title, claves));
        }
    }

    [Fact]
    public void SampleData_RenderModeCompatibility_GroupsAndNotesAreKeysOfTheirResources()
    {
        var claves = Leer(Path.Combine(Demo, "Phydelta.Ph4Blazor.Demo.Client", "Pages", "Guia", "ModosDeRenderGuia.resx")).Keys.ToHashSet(StringComparer.Ordinal);
        var grupos = Phydelta.Ph4Blazor.Demo.Client.Pages.Guia.Compatibilidad.Grupos;

        Assert.All(grupos, g => Assert.Contains($"Grupo{g.Id}", claves));
        Assert.All(grupos.SelectMany(g => g.Filas), f => Assert.Contains($"Nota{f.Id}", claves));
        Assert.Equal(grupos.Count, claves.Count(c => c.StartsWith("Grupo", StringComparison.Ordinal)));
        Assert.Equal(grupos.Sum(g => g.Filas.Count), claves.Count(c => c.StartsWith("Nota", StringComparison.Ordinal)));
    }

    [Fact]
    public void SampleData_ValidationMessages_EachPropertyHasItsKey()
    {
        var claves = Leer(Path.Combine(Demo, "Phydelta.Ph4Blazor.Demo.Client", "Textos", "MensajesDeValidacion.resx")).Keys.ToHashSet(StringComparer.Ordinal);
        var propiedades = typeof(Phydelta.Ph4Blazor.Demo.Client.Textos.MensajesDeValidacion)
            .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Select(p => p.Name)
            .ToList();

        Assert.NotEmpty(propiedades);
        Assert.True(claves.SetEquals(propiedades), "Propiedades y claves de MensajesDeValidacion distintas.");
    }

    [Fact]
    public void SampleData_SignupCountries_OneKeyPerCountry()
    {
        // PasosDelAlta renders the country of position i with the key NombrePais{i}.
        var claves = Leer(Path.Combine(Demo, "Phydelta.Ph4Blazor.Demo.Client", "Pages", "Formularios", "PasosDelAlta.resx")).Keys;

        Assert.Equal(Phydelta.Ph4Blazor.Demo.Client.Pages.Formularios.AltaEnPasos.Paises.Length,
            claves.Count(c => Regex.IsMatch(c, @"^NombrePais\d+$")));
    }

    [Theory]
    [MemberData(nameof(RecursosNeutros))]
    public void Resources_Markup_OnlyAllowedBalancedInlineTags(string recurso)
    {
        foreach (var ruta in new[] { Path.Combine(Demo, recurso) }.Concat(Culturas.Select(c => RutaDeLaCultura(Path.Combine(Demo, recurso), c))))
        {
            foreach (var (clave, texto) in Leer(ruta))
            {
                var abiertas = new Stack<string>();
                foreach (Match etiqueta in Etiquetas().Matches(texto))
                {
                    var nombre = etiqueta.Groups[2].Value.ToLowerInvariant();
                    Assert.True(EtiquetasAdmitidas.Contains(nombre), $"{Path.GetFileName(ruta)} {clave}: etiqueta <{nombre}> no admitida.");
                    Assert.False(Regex.IsMatch(etiqueta.Groups[3].Value, @"\bon\w+\s*=|javascript:", RegexOptions.IgnoreCase),
                        $"{Path.GetFileName(ruta)} {clave}: atributo no admitido en <{nombre}>.");
                    if (etiqueta.Groups[1].Value == "/")
                    {
                        Assert.True(abiertas.TryPop(out var abierta) && abierta == nombre, $"{Path.GetFileName(ruta)} {clave}: </{nombre}> sin abrir.");
                    }
                    else
                    {
                        abiertas.Push(nombre);
                    }
                }
                Assert.True(abiertas.Count == 0, $"{Path.GetFileName(ruta)} {clave}: etiquetas sin cerrar.");
            }
        }
    }

    [Theory]
    [MemberData(nameof(RecursosNeutros))]
    public void Resources_Plurals_EachSingularHasPluralAndViceVersa(string recurso)
    {
        var claves = Leer(Path.Combine(Demo, recurso)).Keys.ToHashSet(StringComparer.Ordinal);

        foreach (var clave in claves.Where(c => c.EndsWith(".One", StringComparison.Ordinal)))
        {
            Assert.Contains(clave[..^".One".Length] + ".Other", claves);
        }
        foreach (var clave in claves.Where(c => c.EndsWith(".Other", StringComparison.Ordinal)))
        {
            Assert.Contains(clave[..^".Other".Length] + ".One", claves);
        }
    }

    [Fact]
    public void Components_UsedKeys_ExistInTheirResources()
    {
        var sinRecurso = new List<string>();
        // The .razor files and their .razor.cs code-behind, which use the resources of the same name.
        var componentes = Directory.EnumerateFiles(Demo, "*.razor", SearchOption.AllDirectories)
            .Concat(Directory.EnumerateFiles(Demo, "*.razor.cs", SearchOption.AllDirectories))
            .Where(EsDelCodigo);
        foreach (var razor in componentes)
        {
            var usos = UsosDeClaves().Matches(File.ReadAllText(razor));
            if (usos.Count == 0)
            {
                continue;
            }

            var recurso = razor.EndsWith(".razor.cs", StringComparison.Ordinal)
                ? razor[..^".razor.cs".Length] + ".resx"
                : Path.ChangeExtension(razor, ".resx");
            if (!File.Exists(recurso))
            {
                sinRecurso.Add($"{Path.GetFileName(razor)}: no tiene {Path.GetFileName(recurso)}");
                continue;
            }

            var claves = Leer(recurso).Keys.ToHashSet(StringComparer.Ordinal);
            foreach (Match uso in usos)
            {
                var clave = uso.Groups[1].Success ? uso.Groups[1].Value : uso.Groups[2].Success ? uso.Groups[2].Value : null;
                if (clave is not null && !claves.Contains(clave))
                {
                    sinRecurso.Add($"{Path.GetFileName(razor)}: {clave}");
                }
                if (uso.Groups[3].Success && !(claves.Contains(uso.Groups[3].Value + ".One") && claves.Contains(uso.Groups[3].Value + ".Other")))
                {
                    sinRecurso.Add($"{Path.GetFileName(razor)}: {uso.Groups[3].Value}.One/.Other");
                }
            }
        }

        Assert.True(sinRecurso.Count == 0, "Claves sin recurso:\n" + string.Join('\n', sinRecurso));
    }

    private static IEnumerable<string> RecursosNeutrosDeLaDemo() =>
        Directory.EnumerateFiles(Demo, "*.resx", SearchOption.AllDirectories)
            .Where(EsDelCodigo)
            .Where(r => !Culturas.Any(c => r.EndsWith($".{c}.resx", StringComparison.OrdinalIgnoreCase)))
            .Order(StringComparer.Ordinal);

    private static bool EsDelCodigo(string ruta)
    {
        var partes = Path.GetRelativePath(Demo, ruta).Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return !partes.Contains("bin") && !partes.Contains("obj");
    }

    private static string RutaDeLaCultura(string neutro, string cultura) => Path.ChangeExtension(neutro, $".{cultura}.resx");

    private static Dictionary<string, string> Leer(string ruta) =>
        XDocument.Load(ruta).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "", StringComparer.Ordinal);

    private static HashSet<string> HuecosDe(string texto) =>
        Huecos().Matches(texto).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    // The markup of a text as a multiset of tags (the order may change when translating).
    private static List<string> EtiquetasDe(string texto) =>
        Etiquetas().Matches(texto).Select(m => m.Groups[1].Value + m.Groups[2].Value.ToLowerInvariant()).Order(StringComparer.Ordinal).ToList();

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

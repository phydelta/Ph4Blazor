using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Demo.Client.Pages.Guia;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The page of third-party projects (<c>/guia/terceros</c>) says the same as the <c>THIRD-PARTY-NOTICES.md</c> file of each
/// package: updating a library without updating the page fails here.
/// </summary>
public sealed partial class ThirdPartyPageTests
{
    // Headings of the notices that are not an included third-party project.
    private static readonly string[] OtrosApartados = ["Images", "Unicons", "TinyMCE (not included)"];

    /// <summary>(package, heading) of each included project.</summary>
    public static TheoryData<string, string> Avisos()
    {
        var datos = new TheoryData<string, string>();
        foreach (var fichero in Directory.EnumerateDirectories(Path.Join(RaizDelRepositorio(), "src"))
                     .Select(d => Path.Join(d, "THIRD-PARTY-NOTICES.md")).Where(File.Exists).Order(StringComparer.Ordinal))
        {
            var paquete = Path.GetFileName(Path.GetDirectoryName(fichero))!;
            foreach (Match apartado in Apartado().Matches(File.ReadAllText(fichero)))
            {
                var titulo = apartado.Groups["titulo"].Value.Trim();
                if (!OtrosApartados.Contains(titulo))
                {
                    datos.Add(paquete, titulo);
                }
            }
        }
        return datos;
    }

    [Theory]
    [MemberData(nameof(Avisos))]
    public void Notice_IsOnThePageWithItsVersion(string paquete, string titulo)
    {
        // The longest name wins: "Leaflet" is also the start of "Leaflet.markercluster".
        var tercero = Terceros.Incluidos.Where(t => titulo.StartsWith(t.Nombre, StringComparison.Ordinal)).MaxBy(t => t.Nombre.Length);

        Assert.True(tercero is not null, $"{paquete}: «{titulo}» is not in Terceros.Incluidos.");
        Assert.Contains(paquete, tercero.Paquetes);
        var version = Version().Match(titulo);
        if (version.Success)
        {
            Assert.True(tercero.Version == version.Value || tercero.Version!.StartsWith(version.Value + ".", StringComparison.Ordinal),
                $"{paquete}: «{titulo}», but the page says {tercero.Version}.");
        }
    }

    [Fact]
    public void Page_IncludedProjects_AreInTheNoticeOfEachPackage()
    {
        // In any part of the file: some notices mention Feather in the text, without a heading.
        var src = Path.Join(RaizDelRepositorio(), "src");

        Assert.All(Terceros.Incluidos, t => Assert.All(t.Paquetes, paquete =>
            Assert.Contains(t.Nombre, File.ReadAllText(Path.Join(src, paquete, "THIRD-PARTY-NOTICES.md")), StringComparison.Ordinal)));
    }

    [Fact]
    public void Page_Links_AreHttpsAndDemoPagesExist()
    {
        Assert.All(Terceros.Incluidos.Concat(Terceros.NoIncluidos), t =>
        {
            Assert.StartsWith("https://", t.Web, StringComparison.Ordinal);
            Assert.StartsWith("https://", t.Repositorio, StringComparison.Ordinal);
            Assert.Contains(t.Pagina, Http.PaginasDeLaDemo.Rutas);
        });
    }

    [GeneratedRegex(@"^## (?<titulo>.+)$", RegexOptions.Multiline)]
    private static partial Regex Apartado();

    [GeneratedRegex(@"\d+(\.\d+)*")]
    private static partial Regex Version();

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

using System.Reflection;
using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The demo's utilities page (#38) shows classes that exist: the common lists, in both themes (the Bootstrap theme
/// with its <c>ph4blazor-compat.css</c> layer); those with <c>TemaPhoenix</c> in the name, only in the Phoenix theme, as
/// the page's note says.
/// </summary>
public class DemoUtilitiesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    private static readonly string HojaDelTemaPhoenix = Leer("Phydelta.Ph4Blazor.Themes.Phoenix", "phoenix.min.css");

    private static readonly string HojasDelTemaBootstrap =
        Leer("Phydelta.Ph4Blazor.Themes.Bootstrap", "bootstrap.min.css") + Leer("Phydelta.Ph4Blazor.Themes.Bootstrap", "ph4blazor-compat.css");

    public static TheoryData<string> Listas
    {
        get
        {
            var datos = new TheoryData<string>();
            foreach (var campo in CamposDeClases())
            {
                datos.Add(campo.Name);
            }
            return datos;
        }
    }

    [Fact]
    public void Page_HasCommonAndPhoenixThemeLists()
    {
        var nombres = CamposDeClases().Select(c => c.Name).ToList();

        Assert.True(nombres.Count(n => n.Contains("TemaPhoenix", StringComparison.Ordinal)) >= 5, string.Join(", ", nombres));
        Assert.True(nombres.Count(n => !n.Contains("TemaPhoenix", StringComparison.Ordinal)) >= 20, string.Join(", ", nombres));
    }

    [Theory]
    [MemberData(nameof(Listas))]
    public void List_ItsClassesExistInTheThemesItNames(string lista)
    {
        var soloPhoenix = lista.Contains("TemaPhoenix", StringComparison.Ordinal);
        var clases = (string[])CamposDeClases().Single(c => c.Name == lista).GetValue(null)!;

        var mal = clases
            .Where(c => !Existe(HojaDelTemaPhoenix, c) || Existe(HojasDelTemaBootstrap, c) == soloPhoenix)
            .Select(c => $"{c} (tema Phoenix: {Existe(HojaDelTemaPhoenix, c)}, tema Bootstrap: {Existe(HojasDelTemaBootstrap, c)})")
            .ToList();

        Assert.True(mal.Count == 0, $"{lista} ({(soloPhoenix ? "solo tema Phoenix" : "común")}):\n{string.Join('\n', mal)}");
    }

    private static IEnumerable<FieldInfo> CamposDeClases()
    {
        var pagina = EnsambladosDeLaLibreria.Demo.GetTypes().Single(t => t.FullName == "Phydelta.Ph4Blazor.Demo.Client.Pages.Utilidades");
        return pagina.GetFields(BindingFlags.NonPublic | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(string[]) && f.IsInitOnly)
            .OrderBy(f => f.Name, StringComparer.Ordinal);
    }

    private static bool Existe(string hoja, string clase) =>
        Regex.IsMatch(hoja, @"\." + Regex.Escape(clase) + @"(?![\w-])");

    private static string Leer(string proyecto, string hoja) =>
        File.ReadAllText(Path.Combine(Raiz, "src", proyecto, "wwwroot", "css", hoja));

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

using System.Reflection;
using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The classes that the demo's utilities page (#38) shows exist in the Bootstrap theme (with its <c>ph4blazor-compat.css</c>
/// layer).
/// </summary>
public class DemoUtilitiesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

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
    public void Page_HasClassLists()
    {
        Assert.True(CamposDeClases().Count() >= 20);
    }

    [Theory]
    [MemberData(nameof(Listas))]
    public void List_ItsClassesExistInTheTheme(string lista)
    {
        var clases = (string[])CamposDeClases().Single(c => c.Name == lista).GetValue(null)!;

        var mal = clases
            .Where(c => !Existe(HojasDelTemaBootstrap, c))
            .ToList();

        Assert.True(mal.Count == 0, $"{lista}:\n{string.Join('\n', mal)}");
    }

    private static IEnumerable<FieldInfo> CamposDeClases()
    {
        var pagina = EnsambladosDeLaLibreria.Demo.GetType("Phydelta.Ph4Blazor.Demo.Client.Pages.Utilidades", throwOnError: true)!;
        return pagina.GetFields(BindingFlags.NonPublic | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(string[]) && f.IsInitOnly)
            .OrderBy(f => f.Name, StringComparer.Ordinal);
    }

    private static bool Existe(string hoja, string clase) =>
        Regex.IsMatch(hoja, @"\." + Regex.Escape(clase) + @"(?![\w-])");

    private static string Leer(string proyecto, string hoja) =>
        File.ReadAllText(Path.Join(Raiz, "src", proyecto, "wwwroot", "css", hoja));

    private static string RaizDelRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Join(dir.FullName, "Ph4Blazor.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new InvalidOperationException("No se encuentra la raíz del repositorio (Ph4Blazor.slnx).");
    }
}

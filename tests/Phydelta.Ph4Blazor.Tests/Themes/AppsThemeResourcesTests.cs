using System.Reflection;
using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes;

/// <summary>
/// The <c>p4b-*</c> classes of the app components (#42: Kanban, Chat, EmojiPicker, Email*, FileManager) are
/// defined in both themes: in <c>ph4blazor-compat.css</c> of the Bootstrap theme and in the compiled sheet
/// <c>phoenix.css</c>; the "Apps (#42)" block uses the Bootstrap variables and logical properties.
/// </summary>
public partial class AppsThemeResourcesTests
{
    private static readonly string Raiz = RaizDelRepositorio();

    private static readonly string HojaCompilada = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Phoenix", "wwwroot", "css", "phoenix.css");

    private static readonly string Compat = Path.Combine(Raiz, "src", "Phydelta.Ph4Blazor.Themes.Bootstrap", "wwwroot", "css", "ph4blazor-compat.css");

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

    // All methods of the provider for the new families, called with their default values and with everything set to true
    // (so that the variants come out: unread, selected, active…).
    private static string[] Clases(IStyleProvider proveedor)
    {
        var metodos = typeof(IStyleProvider).GetMethods()
            .Where(m => m.ReturnType == typeof(string) && PrefijoDeApps().IsMatch(m.Name))
            .ToArray();
        Assert.True(metodos.Length >= 90, $"Se esperaban los métodos de las apps y hay {metodos.Length}.");

        return [.. metodos
            .SelectMany(m => new[] { Invocar(proveedor, m, true), Invocar(proveedor, m, false) })
            .SelectMany(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(c => c.StartsWith("p4b-", StringComparison.Ordinal))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)];
    }

    private static string Invocar(IStyleProvider proveedor, MethodInfo metodo, bool valor)
    {
        var argumentos = metodo.GetParameters().Select(p => p.ParameterType == typeof(bool) ? valor : p.DefaultValue).ToArray();
        return (string)metodo.Invoke(proveedor, argumentos)!;
    }

    private static HashSet<string> Definidas(string css) =>
        SelectorDeClase().Matches(Comentario().Replace(css, "")).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    [Fact]
    public void Classes_OfNewMethods_AreExpected()
    {
        var clases = Clases(new Bootstrap5StyleProvider());

        Assert.Contains("p4b-kanban", clases);
        Assert.Contains("p4b-chat-bubble-own", clases);
        Assert.Contains("p4b-emoji-picker-item", clases);
        Assert.Contains("p4b-email-item-unread", clases);
        Assert.Contains("p4b-file-tile-selected", clases);
        Assert.True(clases.Length > 40);
        Assert.Equal(clases, Clases(new PhoenixStyleProvider()));
    }

    [Fact]
    public void CompiledSheet_AppsClasses_AreAll()
    {
        // The CSS is generated at build time (not versioned); without Node (PhoenixSkipScss) it may not exist.
        Assert.SkipUnless(File.Exists(HojaCompilada), "phoenix.css no está compilado.");

        var definidas = Definidas(File.ReadAllText(HojaCompilada));

        var faltan = Clases(new PhoenixStyleProvider()).Where(c => !definidas.Contains(c)).ToArray();
        Assert.Empty(faltan);
    }

    [Fact]
    public void Compat_AppsClasses_AreAllDefined()
    {
        var definidas = Definidas(File.ReadAllText(Compat));

        var faltan = Clases(new Bootstrap5StyleProvider()).Where(c => !definidas.Contains(c)).ToArray();
        Assert.Empty(faltan);
    }

    [Fact]
    public void Compat_AppsBlock_UsesBootstrapVariablesAndLogicalProperties()
    {
        var css = File.ReadAllText(Compat);
        var inicio = css.IndexOf("Apps (#42)", StringComparison.Ordinal);
        Assert.True(inicio >= 0, "Falta el bloque «Apps (#42)» en ph4blazor-compat.css.");
        var bloque = css[inicio..];

        Assert.Contains("var(--bs-", bloque, StringComparison.Ordinal);
        Assert.DoesNotContain("--phoenix-", bloque, StringComparison.Ordinal);
        Assert.DoesNotMatch(PropiedadFisica(), Comentario().Replace(bloque, ""));
    }

    [GeneratedRegex(@"^(Kanban|Chat|EmojiPicker|Email|FileManager)")]
    private static partial Regex PrefijoDeApps();

    // .class followed by something that cannot be part of the name (space, {, :, ., [, comma, >…).
    [GeneratedRegex(@"\.(-?[_a-zA-Z][_a-zA-Z0-9-]*)(?=[\s{:.,\[>+~)])")]
    private static partial Regex SelectorDeClase();

    [GeneratedRegex(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline)]
    private static partial Regex Comentario();

    [GeneratedRegex(@"(?<![-\w])(?:(?:margin|padding|border)-(?:left|right)|left|right|top|bottom)\s*:")]
    private static partial Regex PropiedadFisica();
}

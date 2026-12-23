using System.Reflection;
using System.Text.RegularExpressions;
using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Themes.Phoenix;

/// <summary>
/// Consistency between the provider, <c>ph4blazor.css</c> and the compiled sheet of the theme (#119): emitted classes, variables
/// used and shared layer in the RTL version.
/// </summary>
public partial class PhoenixThemeResourcesTests
{
    private static string HojaCompiladaRtl => Path.Combine(Path.GetDirectoryName(HojaCompilada)!, "phoenix.rtl.css");

    // Hook classes that the provider emits without a rule in phoenix.css or ph4blazor.css. Each one with its reason.
    private static readonly HashSet<string> ClasesSinEstilo = new(StringComparer.Ordinal)
    {
        // Styled by the package's own CSS (integration sheet or the component's isolated CSS), not by the theme.
        "p4b-calendar-toolbar", // Integrations.Calendar: calendar.css
        "p4b-calendar-event", "p4b-calendar-event-primary", "p4b-calendar-event-secondary", "p4b-calendar-event-success",
        "p4b-calendar-event-danger", "p4b-calendar-event-warning", "p4b-calendar-event-info", "p4b-calendar-event-light",
        "p4b-calendar-event-dark", // calendar.css sets --p4b-calendar-event-color with these classes
        "p4b-chart", "p4b-chart-canvas", "p4b-chart-fallback", // Charts: EChart.razor.css
        "p4b-code-editor", // Integrations.CodeEditor: CodeEditor.razor.css

        // Markers with no style in any sheet of the repository (selected from JS, application CSS or semantic).
        "p4b-calendar-static", "p4b-code-editor-fallback", "p4b-code-editor-readonly", "p4b-command-palette",
        "p4b-command-palette-search", "p4b-leaflet-map-static",
        "p4b-link-preview-host", // ph4blazor.css says so: the container has no rules
        "main",   // LayoutMain: marker for the main content
        "wizard", // WizardPager: marker
        "list",   // SearchBoxList: marker for the results list
        "read",   // NotificationItem: read state, styled by the application
        "slide",  // Carousel: read by Bootstrap's JS (data-bs-ride) and the class has no own rule
    };

    // Variables used without being declared in the sheet that are legitimate, each with its reason.
    private static readonly HashSet<string> VariablesSinDeclarar = new(StringComparer.Ordinal)
    {
        "--phoenix-body-text-align", // Bootstrap uses it in the body reboot without declaring it (SCSS $body-text-align: null): without a value, the property has no effect
    };

    private static string CssCompilado(string ruta)
    {
        Assert.SkipUnless(File.Exists(ruta), $"{Path.GetFileName(ruta)} no está compilado.");
        return Comentario().Replace(File.ReadAllText(ruta), "");
    }

    private static HashSet<string> ClasesDefinidasEn(string css) =>
        Selector().Matches(css)
            .SelectMany(m => ClaseEnSelector().Matches(m.Groups[1].Value).Select(c => c.Groups[1].Value))
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>Values to test for a parameter; <c>null</c> if its type cannot be enumerated.</summary>
    private static object?[]? ValoresDe(Type tipo, MethodInfo metodo)
    {
        var subyacente = Nullable.GetUnderlyingType(tipo);
        var real = subyacente ?? tipo;
        IEnumerable<object?> valores;
        if (real.IsEnum)
        {
            valores = Enum.GetValues(real).Cast<object?>();
            if (real == typeof(Color) && !metodo.Name.StartsWith("TextColor", StringComparison.Ordinal)
                && !metodo.Name.StartsWith("BackgroundColor", StringComparison.Ordinal))
            {
                // Surface colors (body, black, white…) only have text and background utilities.
                valores = valores.Where(c => ((Color)c!).IsThemeColor());
            }
        }
        else if (real == typeof(bool))
        {
            valores = [false, true];
        }
        else if (real == typeof(int))
        {
            valores = [1, 2, 3, 12];
        }
        else
        {
            return null;
        }

        return subyacente is not null ? [null, .. valores] : valores.ToArray();
    }

    private static IEnumerable<object?[]> Combinaciones(object?[][] valores)
    {
        IEnumerable<object?[]> acumulado = [Array.Empty<object?>()];
        foreach (var opciones in valores)
        {
            acumulado = acumulado.SelectMany(prefijo => opciones.Select(o => (object?[])[.. prefijo, o]));
        }

        return acumulado;
    }

    [Fact]
    public void ThemeSheets_ClassesProviderEmits_AreDefined()
    {
        var css = ClasesDefinidasEn(CssCompilado(HojaCompilada));
        css.UnionWith(ClasesDefinidasEn(Css()));
        var proveedor = new PhoenixStyleProvider();
        var emitidas = new Dictionary<string, string>(StringComparer.Ordinal); // class -> method that emits it
        var omitidos = new List<string>();

        var metodos = typeof(PhoenixStyleProvider)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.ReturnType == typeof(string) && !m.IsSpecialName && m.DeclaringType != typeof(object)
                // CSS property and attribute names, not classes.
                && !m.Name.EndsWith("Property", StringComparison.Ordinal) && !m.Name.EndsWith("Attribute", StringComparison.Ordinal));
        foreach (var metodo in metodos)
        {
            var valores = metodo.GetParameters().Select(p => ValoresDe(p.ParameterType, metodo)).ToArray();
            if (valores.Any(v => v is null))
            {
                omitidos.Add(metodo.Name);
                continue;
            }

            foreach (var argumentos in Combinaciones(valores!))
            {
                string? texto;
                try
                {
                    texto = (string?)metodo.Invoke(proveedor, argumentos);
                }
                catch (TargetInvocationException ex) when (ex.InnerException is ArgumentException)
                {
                    continue; // combination the provider rejects by contract
                }

                foreach (var clase in (texto ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    emitidas.TryAdd(clase, metodo.Name);
                }
            }
        }

        Assert.NotEmpty(emitidas);
        var faltan = emitidas
            .Where(e => !css.Contains(e.Key) && !ClasesSinEstilo.Contains(e.Key))
            .Select(e => $"{e.Key} ({e.Value})")
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.True(faltan.Length == 0,
            $"Clases del proveedor sin definir en phoenix.css ni en ph4blazor.css: {string.Join(' ', faltan)}. " +
            $"Métodos no evaluados por sus parámetros: {string.Join(' ', omitidos)}");
    }

    [Fact]
    public void ThemeSheets_PhoenixVariablesUsed_AreDeclared()
    {
        var compilada = CssCompilado(HojaCompilada);
        var declaradas = Declaracion().Matches(compilada).Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

        foreach (var (nombre, css) in new[] { ("ph4blazor.css", Css()), ("phoenix.css", compilada) })
        {
            var sinDeclarar = UsoDeVariable().Matches(css)
                .Where(m => m.Groups[2].Value == ")") // without a fallback value
                .Select(m => m.Groups[1].Value)
                .Where(v => !declaradas.Contains(v) && !VariablesSinDeclarar.Contains(v))
                .Distinct()
                .Order(StringComparer.Ordinal)
                .ToArray();

            Assert.True(sinDeclarar.Length == 0, $"{nombre} usa variables sin declarar en phoenix.css: {string.Join(' ', sinDeclarar)}");
        }
    }

    [Fact]
    public void RtlSheet_CompatLayer_IsIdenticalToLtr()
    {
        Assert.SkipUnless(File.Exists(HojaCompilada) && File.Exists(HojaCompiladaRtl), "phoenix.css o phoenix.rtl.css no están compilados.");
        var ltr = File.ReadAllText(HojaCompilada);
        var rtl = File.ReadAllText(HojaCompiladaRtl);

        var inicio = ltr.IndexOf("/*rtl:begin:ignore*/", StringComparison.Ordinal);
        var fin = ltr.IndexOf("/*rtl:end:ignore*/", StringComparison.Ordinal);
        Assert.True(inicio >= 0 && fin > inicio, "phoenix.css no delimita la capa compartida con rtl:begin:ignore / rtl:end:ignore.");

        // rtlcss removes the directives, so phoenix.rtl.css is searched for the block as is, without spaces.
        var bloque = SinEspacios(ltr[(inicio + "/*rtl:begin:ignore*/".Length)..fin]);
        Assert.True(bloque.Length > 1000, "El bloque de la capa compartida está vacío.");
        Assert.Contains(bloque, SinEspacios(rtl), StringComparison.Ordinal);
    }

    private static string SinEspacios(string texto) => EspaciosEnBlanco().Replace(texto, "");

    [GeneratedRegex(@"([^{}]+)\{")]
    private static partial Regex Selector();

    [GeneratedRegex(@"\.(-?[_a-zA-Z][\w-]*)")]
    private static partial Regex ClaseEnSelector();

    [GeneratedRegex(@"(--[\w-]+)\s*:")]
    private static partial Regex Declaracion();

    // var(--phoenix-x) or var(--phoenix-x, fallback): the second group is ")" or ",".
    [GeneratedRegex(@"var\(\s*(--phoenix-[\w-]+)\s*([,)])")]
    private static partial Regex UsoDeVariable();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosEnBlanco();
}

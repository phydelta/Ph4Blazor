using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The demo snippets (#38) can be copied as they are: Razor that compiles in what can be checked without compiling
/// (the at sign in the text escaped, field initializers that do not use other instance fields) and in English, without the
/// Spanish of the demo's names.
/// </summary>
public partial class CopyableSnippetsTests
{
    public static TheoryData<string, string> Snippets => DemoSnippetsTests.Snippets;

    [Theory]
    [MemberData(nameof(Snippets))]
    public void Snippet_EscapesAtSignInText(string snippet, string codigo)
    {
        Assert.True(ArrobasSueltas(codigo).Count == 0,
            $"{snippet}: «@» sin escapar en el texto del marcado (va como «@@»):\n{string.Join('\n', ArrobasSueltas(codigo))}");
    }

    [Theory]
    [MemberData(nameof(Snippets))]
    public void Snippet_WithoutInitializersUsingOtherInstanceFields(string snippet, string codigo)
    {
        // CS0236: a field initializer cannot read another instance field (make it static or do it in OnInitialized).
        var errores = InicializadoresConCamposDeInstancia(codigo);

        Assert.True(errores.Count == 0, $"{snippet}:\n{string.Join('\n', errores)}");
    }

    [Theory]
    [MemberData(nameof(Snippets))]
    public void Snippet_InEnglish(string snippet, string codigo)
    {
        var castellano = Castellano(codigo);

        Assert.True(castellano.Count == 0, $"{snippet}: en castellano: {string.Join(", ", castellano)}");
    }

    [Theory]
    [InlineData("<td>@@mdo</td>")]
    [InlineData("<td>@name</td><td>@(a + b)</td><p>@T(\"x\")</p>")]
    [InlineData("<a href=\"mailto:x@example.com\">x@example.com</a>")]
    [InlineData("@code {\n    RenderFragment f = @<b>x</b>;\n}")]
    [InlineData("@* Note: @ *@")]
    [InlineData("<CodeEditor CompletionTriggers=\"@([\"[@\", \"#\"])\" />")]
    public void StrayAtSigns_InValidMarkup_None(string codigo) => Assert.Empty(ArrobasSueltas(codigo));

    [Theory]
    [InlineData("<span>@</span>")]
    [InlineData("<InputGroupText>@</InputGroupText>")]
    [InlineData("<div>\n  @<b>x</b>\n</div>")]
    public void StrayAtSigns_InvalidMarkup_FindsThem(string codigo) => Assert.NotEmpty(ArrobasSueltas(codigo));

    [Theory]
    [InlineData("@code {\n    private readonly string[] _months = [\"Jan\"];\n    private readonly Options _o = new() { Data = _months };\n}", "_o")]
    [InlineData("@code {\n    private int[] _values = [1];\n    private int _count = _values.Length;\n}", "_count")]
    public void Initializers_WithAnotherInstanceField_FindsThem(string codigo, string campo) =>
        Assert.Contains(InicializadoresConCamposDeInstancia(codigo), e => e.Contains(campo, StringComparison.Ordinal));

    [Theory]
    [InlineData("@code {\n    private static readonly string[] Months = [\"Jan\"];\n    private readonly Options _o = new() { Data = Months };\n}")]
    [InlineData("@code {\n    private readonly string[] _months = [\"Jan\"];\n    private Options _o = default!;\n    protected override void OnInitialized() => _o = new() { Data = _months };\n}")]
    [InlineData("@code {\n    private bool _open;\n    private void Toggle() => _open = !_open;\n}")]
    public void Initializers_WithoutAnotherInstanceField_None(string codigo) =>
        Assert.Empty(InicializadoresConCamposDeInstancia(codigo));

    [Theory]
    [InlineData("<Button OnClick=\"AlCerrar\">Close</Button>", "Al, Cerrar")]
    [InlineData("<Accordion><AccordionItem Title=\"Envío\" /></Accordion>", "Envío")]
    [InlineData("@code { private Medallero[] _rows = []; }", "Medallero")]
    public void Spanish_FindsIt(string codigo, string esperado) =>
        Assert.Equal(esperado, string.Join(", ", Castellano(codigo)));

    [Theory]
    [InlineData("<Ph4Culture Culture=\"es-ES\"><DatePicker @bind-Value=\"date\" /></Ph4Culture>")]
    [InlineData("<Button OnClick=\"Close\">Close</Button> <Alert Color=\"Color.Info\">Sent</Alert>")]
    public void Spanish_English_IsNotFound(string codigo) => Assert.Empty(Castellano(codigo));

    // An at sign in the markup that does not start an expression: followed by a space, '<', end or punctuation, and not escaped.
    private static List<string> ArrobasSueltas(string codigo)
    {
        var marcado = MarcadoSinCodeNiComentarios(codigo);
        return ArrobaSuelta().Matches(marcado).Select(m => Linea(marcado, m.Index)).ToList();
    }

    private static string Linea(string texto, int indice)
    {
        var inicio = texto.LastIndexOf('\n', Math.Max(indice - 1, 0)) + 1;
        var fin = texto.IndexOf('\n', indice);
        return texto[inicio..(fin < 0 ? texto.Length : fin)].Trim();
    }

    private static string MarcadoSinCodeNiComentarios(string codigo)
    {
        var sinComentarios = ComentarioRazor().Replace(codigo, "");
        var code = Regex.Match(sinComentarios, @"(?m)^\s*@code\s*\{");
        return code.Success ? sinComentarios[..code.Index] : sinComentarios;
    }

    private static List<string> InicializadoresConCamposDeInstancia(string codigo)
    {
        var code = Regex.Match(codigo, @"@code\s*\{");
        if (!code.Success)
        {
            return [];
        }
        var cuerpo = codigo[(code.Index + code.Length)..];
        var campos = CampoDeInstancia().Matches(cuerpo).Select(m => m.Groups["nombre"].Value).ToHashSet(StringComparer.Ordinal);
        var errores = new List<string>();
        foreach (Match campo in CampoDeInstancia().Matches(cuerpo))
        {
            if (!campo.Groups["igual"].Success)
            {
                continue;
            }
            var inicializador = Inicializador(cuerpo, campo.Index + campo.Length);
            var usados = Regex.Matches(inicializador, @"(?<![\w.])_\w+").Select(m => m.Value)
                .Where(n => n != campo.Groups["nombre"].Value && campos.Contains(n)).Distinct().ToList();
            if (usados.Count > 0)
            {
                errores.Add($"{campo.Groups["nombre"].Value} usa {string.Join(", ", usados)}");
            }
        }
        return errores;
    }

    // From the '=' to the ';' that closes the declaration, skipping what is between braces, brackets and parentheses.
    private static string Inicializador(string texto, int desde)
    {
        var profundidad = 0;
        for (var i = desde; i < texto.Length; i++)
        {
            switch (texto[i])
            {
                case '(' or '[' or '{':
                    profundidad++;
                    break;
                case ')' or ']' or '}':
                    profundidad--;
                    break;
                case ';' when profundidad <= 0:
                    return texto[desde..i];
            }
        }
        return texto[desde..];
    }

    private static List<string> Castellano(string codigo)
    {
        var sinUrls = Regex.Replace(codigo, @"\b[\w-]+=""[a-z]{2}(-[A-Z]{2})?""", "");
        var acentos = PalabraConAcento().Matches(sinUrls).Select(m => m.Value);
        var palabras = Identificador().Matches(sinUrls)
            .SelectMany(m => PalabraDeIdentificador().Matches(m.Value).Select(p => p.Value))
            .Where(p => p.Any(char.IsLower) && PalabrasEnCastellano.Contains(p)); // AL: some initials.
        return acentos.Concat(palabras).Distinct().ToList();
    }

    // Words from the demo's names and data that leaked into the snippets.
    private static readonly HashSet<string> PalabrasEnCastellano = new(StringComparer.OrdinalIgnoreCase)
    {
        "Accion", "Aceptar", "Al", "Alta", "Menos", "Apellido", "Atajo", "Buscar", "Cerrar", "Confirmar", "Correo", "Datos",
        "Elegir", "Empleado", "Envio", "Fotos", "Localizador", "Medallero", "Miembro", "Miembros", "Nombre", "Oros",
        "Orden", "Pagina", "Pais", "Paseo", "Pasos", "Playa", "Producto", "Provincia", "Publicacion", "Recientes",
        "Registro", "Retirada", "Separada", "Titulo", "Validador",
    };

    [GeneratedRegex(@"(?<![@\w.:/\[""'-])@(?!@)(?=[\s<>)\]},;]|$)|(?<![@\w])@<", RegexOptions.Multiline)]
    private static partial Regex ArrobaSuelta();

    [GeneratedRegex(@"@\*.*?\*@", RegexOptions.Singleline)]
    private static partial Regex ComentarioRazor();

    [GeneratedRegex(@"(?m)^[ \t]*(?:(?:private|protected|internal|public|readonly|required)\s+)*(?!static\b|const\b|return\b|var\b)[\w.<>\[\],?]+(?:<[^;=()]*>)?[\w\[\]?]*\s+(?<nombre>_\w+)\s*(?<igual>=(?!>))?")]
    private static partial Regex CampoDeInstancia();

    [GeneratedRegex(@"\p{L}*[áéíóúñÁÉÍÓÚÑ¿¡]\p{L}*")]
    private static partial Regex PalabraConAcento();

    [GeneratedRegex(@"[A-Za-z_][A-Za-z0-9_]*")]
    private static partial Regex Identificador();

    // AlCerrar → Al, Cerrar; _medallero → medallero.
    [GeneratedRegex(@"[A-Z]?[a-z]+|[A-Z]+(?![a-z])")]
    private static partial Regex PalabraDeIdentificador();
}

using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor.Demo.Tests.Documentation;

/// <summary>
/// The code the demo examples show is not compiled: they are <c>Codigo*</c> constants of the pages. This
/// test reads their Razor markup and checks that each component exists and that each attribute is one of its parameters, so
/// that a snippet does not fall behind when the API changes.
/// </summary>
public partial class DemoSnippetsTests
{
    /// <summary>Text constants <c>Codigo*</c> of the demo's types: (type.constant, code).</summary>
    public static TheoryData<string, string> Snippets
    {
        get
        {
            var datos = new TheoryData<string, string>();
            foreach (var tipo in EnsambladosDeLaLibreria.Demo.GetTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
            {
                foreach (var campo in tipo.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
                             .Where(f => f.IsLiteral && f.FieldType == typeof(string) && f.Name.StartsWith("Codigo", StringComparison.Ordinal))
                             .OrderBy(f => f.Name, StringComparer.Ordinal))
                {
                    datos.Add($"{tipo.Name}.{campo.Name}", (string)campo.GetRawConstantValue()!);
                }
            }
            return datos;
        }
    }

    [Fact]
    public void Snippets_HaveCodeConstants()
    {
        Assert.True(Snippets.Count > 200, $"Solo {Snippets.Count} constantes Codigo*.");
    }

    [Theory]
    [MemberData(nameof(Snippets))]
    public void Snippet_CitesExistingComponentsAndParameters(string snippet, string codigo)
    {
        var errores = Errores(codigo);
        Assert.True(errores.Count == 0, $"{snippet}:\n{string.Join('\n', errores)}");
    }

    [Theory]
    [InlineData("""<Button Color="Color.Primary" OnClick="() => n++">Ok</Button>""")]
    [InlineData("""<FormInput @bind-Value="m.Nombre" @bind-Value:event="oninput" aria-label="x" data-test='1' @ref="campo" @key="k" />""")]
    [InlineData("""<DataTable TItem="Pedido" Items="pedidos"><ToolbarContent>x</ToolbarContent><PropertyColumn Property="p => p.Id" Title="Id" /></DataTable>""")]
    [InlineData("""<ThemeHead Nonce="@nonce" />""")]
    [InlineData("""<EditForm Model="m"><InputText @bind-Value="m.Nombre" /></EditForm>""")]
    [InlineData("""var lista = new List<Pedido>(); x = typeof(DataTable<>); @code { <Inexistente /> }""")]
    [InlineData("""@* <Inexistente /> *@ <p class="a">texto</p>""")]
    public void Errors_ValidMarkup_HasNone(string codigo)
    {
        Assert.Empty(Errores(codigo));
    }

    [Theory]
    [InlineData("""<Inexistente />""", "Inexistente")]
    [InlineData("""<Button Colour="Color.Primary" />""", "Colour")]
    [InlineData("""<Card><CardBody><Pie>x</Pie></CardBody></Card>""", "Pie")]
    [InlineData("""<Alert Dismissable="true">x</Alert>""", "Dismissable")]
    [InlineData("""<Button Color="Color.Primery" />""", "Color.Primery")]
    [InlineData("""@code { var v = ButtonVariant.Neutro; }""", "ButtonVariant.Neutro")]
    public void Errors_ForNonexistentComponentOrParameter(string codigo, string citado)
    {
        Assert.Contains(Errores(codigo), e => e.Contains(citado, StringComparison.Ordinal));
    }

    /// <summary>Unknown components and attributes that are not parameters in the markup of <paramref name="codigo"/>.</summary>
    public static IReadOnlyList<string> Errores(string codigo)
    {
        var errores = new List<string>(ValoresDeEnumInexistentes(codigo));
        var abiertos = new Stack<(string Nombre, Type[] Tipos)>();
        var texto = SinBloquesDeCodigoNiComentarios(codigo);

        for (var i = 0; i < texto.Length; i++)
        {
            if (texto[i] != '<' || !EmpiezaEtiqueta(texto, i))
            {
                continue;
            }

            var cierre = i + 1 < texto.Length && texto[i + 1] == '/';
            var inicio = i + (cierre ? 2 : 1);
            var fin = inicio;
            while (fin < texto.Length && (char.IsLetterOrDigit(texto[fin]) || texto[fin] is '.' or '_'))
            {
                fin++;
            }
            var nombre = texto[inicio..fin];
            if (nombre.Length == 0 || !char.IsUpper(nombre[0]))
            {
                continue; // HTML or a C# generic (List<Pedido>, already discarded by EmpiezaEtiqueta).
            }

            if (cierre)
            {
                while (abiertos.Count > 0 && abiertos.Pop().Nombre != nombre)
                {
                    // The tags left open inside this one are discarded too.
                }
                continue;
            }

            var (atributos, autocierre, siguiente) = Atributos(texto, fin);
            i = siguiente;
            var tipos = Resolver(nombre);
            if (tipos.Length == 0)
            {
                // A RenderFragment parameter of the component that contains it (<ChildContent>, <Columns>…).
                if (abiertos.Count == 0 || !abiertos.Peek().Tipos.Any(t => EsFragmento(t, nombre)))
                {
                    errores.Add($"<{nombre}> no es un componente ni un parámetro RenderFragment del que lo contiene");
                }
                if (!autocierre)
                {
                    abiertos.Push((nombre, []));
                }
                continue;
            }

            foreach (var atributo in atributos.Select(NombreDelParametro).OfType<string>().Where(a => a.Length > 0))
            {
                if (!tipos.Any(t => AdmiteAtributo(t, atributo)))
                {
                    errores.Add($"<{nombre}> no tiene el parámetro {atributo}");
                }
            }
            if (!autocierre)
            {
                abiertos.Push((nombre, tipos));
            }
        }
        return errores;
    }

    // Color.Primery, ButtonVariant.Neutro: a value that does not exist in an enum of the library (in the markup and in C#).
    private static IEnumerable<string> ValoresDeEnumInexistentes(string codigo) =>
        from m in ValorDeEnum().Matches(codigo)
        let tipos = EnsambladosDeLaLibreria.Enums[m.Groups[1].Value].ToList()
        where tipos.Count > 0 && !tipos.Any(t => Enum.GetNames(t).Contains(m.Groups[2].Value, StringComparer.Ordinal))
        select $"{m.Value} no es un valor de {m.Groups[1].Value}";

    [GeneratedRegex(@"(?<![\w.])([A-Z]\w*)\.([A-Z]\w*)\b")]
    private static partial Regex ValorDeEnum();

    // A markup tag: a closing tag (</X>) anywhere; an opening one, at the start or after a space, '>',
    // '@', '(', '{' or a quote. Discards C# generics (List<Pedido>) and comparisons (a<b).
    private static bool EmpiezaEtiqueta(string texto, int i) =>
        i == 0 || (i + 1 < texto.Length && texto[i + 1] == '/') ||
        char.IsWhiteSpace(texto[i - 1]) || texto[i - 1] is '>' or '@' or '(' or '{' or '"' or '\'';

    private static Type[] Resolver(string nombre)
    {
        var simple = nombre.Contains('.', StringComparison.Ordinal) ? nombre[(nombre.LastIndexOf('.') + 1)..] : nombre;
        var tipos = EnsambladosDeLaLibreria.PorEtiqueta[simple];
        if (nombre.Contains('.', StringComparison.Ordinal))
        {
            // Full name (<Phydelta.Ph4Blazor.Themes.Bootstrap.ThemeHead />): the one in the given namespace.
            tipos = tipos.Where(t => $"{t.Namespace}.{simple}" == nombre);
        }
        return [.. tipos];
    }

    private static bool EsFragmento(Type componente, string nombre) =>
        Parametro(componente, nombre) is { } p &&
        (p.PropertyType == typeof(RenderFragment) ||
         (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(RenderFragment<>)));

    private static bool AdmiteAtributo(Type componente, string atributo)
    {
        if (Parametro(componente, atributo) is not null)
        {
            return true;
        }
        if (componente.IsGenericTypeDefinition && componente.GetGenericArguments().Any(a => a.Name == atributo))
        {
            return true; // TItem="Pedido"
        }
        // An HTML attribute (lowercase or with a hyphen) is collected by CaptureUnmatchedValues; one in PascalCase is a misspelled
        // parameter.
        return !char.IsUpper(atributo[0]) &&
               componente.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                   .Any(p => p.GetCustomAttribute<ParameterAttribute>()?.CaptureUnmatchedValues == true);
    }

    private static PropertyInfo? Parametro(Type componente, string nombre) =>
        componente.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(p => p.Name == nombre && p.GetCustomAttribute<ParameterAttribute>() is not null);

    // Parameter that an attribute goes to: Value for @bind-Value(:event…); null for the directives (@ref, @key,
    // @onclick, @attributes, @rendermode…), which are not parameters. Context in a fragment is the name of its argument.
    private static string? NombreDelParametro(string atributo)
    {
        if (atributo.StartsWith("@bind-", StringComparison.Ordinal))
        {
            var nombre = atributo["@bind-".Length..];
            var dosPuntos = nombre.IndexOf(':', StringComparison.Ordinal);
            return dosPuntos < 0 ? nombre : nombre[..dosPuntos];
        }
        return atributo.StartsWith('@') || atributo == "Context" ? null : atributo;
    }

    // Attribute names from 'desde' to the end of the tag; respects the values in quotes and the
    // unquoted @(...) values.
    private static (List<string> Atributos, bool Autocierre, int Fin) Atributos(string texto, int desde)
    {
        var atributos = new List<string>();
        var i = desde;
        while (i < texto.Length)
        {
            var c = texto[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (c == '>')
            {
                return (atributos, false, i);
            }
            else if (c == '/' && i + 1 < texto.Length && texto[i + 1] == '>')
            {
                return (atributos, true, i + 1);
            }
            else
            {
                var inicio = i;
                while (i < texto.Length && !char.IsWhiteSpace(texto[i]) && texto[i] is not '=' and not '>' &&
                       !(texto[i] == '/' && i + 1 < texto.Length && texto[i + 1] == '>'))
                {
                    i++;
                }
                atributos.Add(texto[inicio..i]);
                if (i < texto.Length && texto[i] == '=')
                {
                    i = FinDelValor(texto, i + 1);
                }
                if (i == inicio)
                {
                    i++; // Stray character: advance so as not to loop forever.
                }
            }
        }
        return (atributos, true, texto.Length - 1);
    }

    private static int FinDelValor(string texto, int i)
    {
        if (i >= texto.Length)
        {
            return i;
        }
        if (texto[i] is '"' or '\'')
        {
            var comilla = texto[i];
            if (i + 2 < texto.Length && texto[i + 1] == '@' && texto[i + 2] == '(')
            {
                // "@(v => v.ToString("C0"))": the quotes inside do not close the value.
                var finDeLaExpresion = Cerrar(texto, i + 2, '(', ')');
                var cierre = texto.IndexOf(comilla, finDeLaExpresion);
                return cierre < 0 ? texto.Length : cierre + 1;
            }
            var fin = texto.IndexOf(comilla, i + 1);
            return fin < 0 ? texto.Length : fin + 1;
        }
        if (texto[i] == '@' && i + 1 < texto.Length && texto[i + 1] == '(')
        {
            return Cerrar(texto, i + 1, '(', ')');
        }
        while (i < texto.Length && !char.IsWhiteSpace(texto[i]) && texto[i] != '>')
        {
            i++;
        }
        return i;
    }

    // Position after the closing that balances the opening of text[i].
    private static int Cerrar(string texto, int i, char apertura, char cierre)
    {
        var nivel = 0;
        for (; i < texto.Length; i++)
        {
            if (texto[i] == apertura)
            {
                nivel++;
            }
            else if (texto[i] == cierre && --nivel == 0)
            {
                return i + 1;
            }
        }
        return texto.Length;
    }

    // Removes @code { … } (C#, not markup) and the @* … *@ comments.
    private static string SinBloquesDeCodigoNiComentarios(string codigo)
    {
        var resultado = new StringBuilder();
        for (var i = 0; i < codigo.Length;)
        {
            if (string.CompareOrdinal(codigo, i, "@*", 0, 2) == 0)
            {
                var fin = codigo.IndexOf("*@", i + 2, StringComparison.Ordinal);
                i = fin < 0 ? codigo.Length : fin + 2;
            }
            else if (string.CompareOrdinal(codigo, i, "@code", 0, 5) == 0 && codigo.IndexOf('{', i) is var llave and >= 0)
            {
                i = Cerrar(codigo, llave, '{', '}');
            }
            else
            {
                resultado.Append(codigo[i++]);
            }
        }
        return resultado.ToString();
    }
}

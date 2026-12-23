using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace Phydelta.Ph4Blazor.Demo.Client.Documentacion;

/// <summary>
/// XML documentation of the library (#38): the <c>.xml</c> files of the <c>Phydelta.Ph4Blazor*</c> assemblies are embedded
/// in this assembly (<c>ApiXml/{assembly}.xml</c>, target <c>IncrustarDocumentacionXml</c> of the <c>.csproj</c>), so they
/// are read the same way in Server, WebAssembly and Auto. It is in English (#130), in both languages of the demo.
/// </summary>
public static partial class DocumentacionXml
{
    /// <summary>Prefix of the embedded resources.</summary>
    public const string PrefijoDelRecurso = "ApiXml/";

    // Members per assembly ("P:Ns.Type.Property" → <member>), loaded the first time they are requested.
    private static readonly ConcurrentDictionary<string, Lazy<IReadOnlyDictionary<string, XElement>>> Ensamblados = new();

    /// <summary>
    /// Summary (<c>&lt;summary&gt;</c>) of <paramref name="propiedad"/> as HTML (see <see cref="AHtml"/>), resolving
    /// <c>&lt;inheritdoc/&gt;</c>; <see langword="null"/> if it is not documented (e.g. the ASP.NET Core ones).
    /// </summary>
    public static string? ResumenEnHtml(PropertyInfo propiedad)
    {
        ArgumentNullException.ThrowIfNull(propiedad);
        var resumen = Resumen(propiedad);
        return resumen is null ? null : AHtml(resumen);
    }

    /// <summary>
    /// Summary (<c>&lt;summary&gt;</c>) of a type as HTML; <see langword="null"/> if it is not documented.
    /// </summary>
    public static string? ResumenEnHtml(Type tipo)
    {
        ArgumentNullException.ThrowIfNull(tipo);
        var resumen = Buscar(tipo.Assembly, "T:" + NombreXml(tipo))?.Element("summary");
        return resumen is null ? null : AHtml(resumen);
    }

    /// <summary>XML identifier of a type (<c>Ns.DataTable`1</c>, with <c>.</c> in nested types).</summary>
    public static string NombreXml(Type tipo)
    {
        ArgumentNullException.ThrowIfNull(tipo);
        var definicion = tipo.IsGenericType ? tipo.GetGenericTypeDefinition() : tipo;
        return (definicion.FullName ?? definicion.Name).Replace('+', '.');
    }

    private static XElement? Resumen(PropertyInfo propiedad)
    {
        var tipo = propiedad.DeclaringType!;
        var miembro = Buscar(tipo.Assembly, $"P:{NombreXml(tipo)}.{propiedad.Name}");
        if (miembro?.Element("inheritdoc") is { } herencia)
        {
            return ResumenHeredado(herencia, tipo, propiedad.Name);
        }
        return miembro?.Element("summary");
    }

    // <inheritdoc cref="..."/> or, without cref, the same property in the base chain and in the interfaces.
    private static XElement? ResumenHeredado(XElement herencia, Type tipo, string nombre)
    {
        if (herencia.Attribute("cref")?.Value is { } cref)
        {
            var ensamblado = tipo.Assembly;
            return Buscar(ensamblado, cref)?.Element("summary");
        }

        IEnumerable<Type> candidatos = [.. Bases(tipo), .. tipo.GetInterfaces()];
        foreach (var candidato in candidatos)
        {
            var heredada = candidato.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .FirstOrDefault(p => p.Name == nombre);
            if (heredada is not null && Resumen(heredada) is { } resumen)
            {
                return resumen;
            }
        }
        return null;
    }

    private static IEnumerable<Type> Bases(Type tipo)
    {
        for (var b = tipo.BaseType; b is not null; b = b.BaseType)
        {
            yield return b.IsGenericType ? b.GetGenericTypeDefinition() : b;
        }
    }

    private static XElement? Buscar(Assembly ensamblado, string id)
    {
        var nombre = ensamblado.GetName().Name ?? "";
        var miembros = Ensamblados.GetOrAdd(nombre, n => new Lazy<IReadOnlyDictionary<string, XElement>>(() => Cargar(n))).Value;
        return miembros.GetValueOrDefault(id);
    }

    private static Dictionary<string, XElement> Cargar(string ensamblado)
    {
        using var flujo = typeof(DocumentacionXml).Assembly.GetManifestResourceStream($"{PrefijoDelRecurso}{ensamblado}.xml");
        if (flujo is null)
        {
            return [];
        }

        // In streaming: only the members of types and properties are built; methods (most of the file) are
        // skipped without loading them, which costs in WebAssembly without AOT. Not IgnoreWhitespace, which would lose the space between two
        // tags (<see/> <see/>).
        var miembros = new Dictionary<string, XElement>(StringComparer.Ordinal);
        using var lector = XmlReader.Create(flujo, new XmlReaderSettings { IgnoreComments = true, DtdProcessing = DtdProcessing.Prohibit });
        lector.MoveToContent();
        while (!lector.EOF)
        {
            if (lector.NodeType == XmlNodeType.Element && lector.Name == "member" &&
                lector.GetAttribute("name") is { } id &&
                (id.StartsWith("P:", StringComparison.Ordinal) || id.StartsWith("T:", StringComparison.Ordinal)))
            {
                miembros[id] = (XElement)XNode.ReadFrom(lector);
            }
            else if (lector.NodeType == XmlNodeType.Element && lector.Name == "member")
            {
                lector.Skip();
            }
            else
            {
                lector.Read();
            }
        }
        return miembros;
    }

    /// <summary>
    /// HTML of a documentation fragment: the text encoded; <c>&lt;c&gt;</c>, <c>&lt;see cref&gt;</c>,
    /// <c>&lt;see langword&gt;</c>, <c>&lt;paramref&gt;</c> and <c>&lt;typeparamref&gt;</c> as <c>&lt;code&gt;</c>;
    /// <c>&lt;b&gt;</c>/<c>&lt;i&gt;</c>/<c>&lt;em&gt;</c> as <c>&lt;strong&gt;</c>/<c>&lt;em&gt;</c>;
    /// <c>&lt;see href&gt;</c> as a link (only <c>http</c>/<c>https</c>) and <c>&lt;para&gt;</c> as a line break. The
    /// rest, only its text.
    /// </summary>
    public static string AHtml(XElement fragmento)
    {
        ArgumentNullException.ThrowIfNull(fragmento);
        var html = new StringBuilder();
        Escribir(fragmento.Nodes(), html);
        return EspaciosNormalizados(html.ToString());
    }

    private static void Escribir(IEnumerable<XNode> nodos, StringBuilder html)
    {
        foreach (var nodo in nodos)
        {
            switch (nodo)
            {
                case XText texto:
                    EscribirTexto(texto.Value, html);
                    break;
                case XElement e:
                    EscribirElemento(e, html);
                    break;
            }
        }
    }

    // The default texts in Spanish that the documentation cites, (es: "Recordarme") or (es: "Anterior"/"Siguiente"), are marked with their language:
    // so screen readers pronounce them well and they do not count as untranslated text of the English page.
    private static void EscribirTexto(string texto, StringBuilder html)
    {
        var desde = 0;
        foreach (Match cita in CitaEnCastellano().Matches(texto))
        {
            html.Append(Codificar(texto[desde..cita.Index]));
            html.Append("(es: <span lang=\"es\">").Append(Codificar(cita.Groups[1].Value)).Append("</span>)");
            desde = cita.Index + cita.Length;
        }
        html.Append(Codificar(texto[desde..]));
    }

    [GeneratedRegex("""\(es: ("[^"]*"(?:\s*[/,]\s*"[^"]*")*)\)""")]
    private static partial Regex CitaEnCastellano();

    private static void EscribirElemento(XElement e, StringBuilder html)
    {
        switch (e.Name.LocalName)
        {
            case "c":
                Envolver("code", e, html);
                break;
            case "b" or "strong":
                Envolver("strong", e, html);
                break;
            case "i" or "em":
                Envolver("em", e, html);
                break;
            case "para":
                if (html.Length > 0)
                {
                    html.Append("<br />");
                }
                Escribir(e.Nodes(), html);
                break;
            case "paramref" or "typeparamref":
                Codigo(e.Attribute("name")?.Value, html);
                break;
            case "see" or "seealso":
                Referencia(e, html);
                break;
            default:
                Escribir(e.Nodes(), html);
                break;
        }
    }

    private static void Referencia(XElement e, StringBuilder html)
    {
        if (e.Attribute("langword")?.Value is { } palabra)
        {
            Codigo(palabra, html);
        }
        else if (e.Attribute("href")?.Value is { } href &&
                 Uri.TryCreate(href, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
        {
            html.Append("<a href=\"").Append(Codificar(uri.AbsoluteUri)).Append("\">");
            html.Append(Codificar(e.Value.Length > 0 ? e.Value : href)).Append("</a>");
        }
        else if (e.Attribute("cref")?.Value is { } cref)
        {
            Codigo(e.Value.Length > 0 ? e.Value : NombreCorto(cref), html);
        }
        else
        {
            Escribir(e.Nodes(), html);
        }
    }

    /// <summary>
    /// Readable name of a <c>cref</c>: <c>T:Ns.Color</c> → <c>Color</c>; <c>P:Ns.Button.Href</c> →
    /// <c>Button.Href</c>; <c>M:Ns.CssBuilder.AddClass(System.String)</c> → <c>CssBuilder.AddClass</c>; <c>`1</c> →
    /// <c>&lt;T&gt;</c>.
    /// </summary>
    public static string NombreCorto(string cref)
    {
        ArgumentNullException.ThrowIfNull(cref);
        var tipo = cref.Length > 2 && cref[1] == ':' ? cref[0] : 'T';
        var nombre = cref.Length > 2 && cref[1] == ':' ? cref[2..] : cref;
        var parentesis = nombre.IndexOf('(', StringComparison.Ordinal);
        if (parentesis >= 0)
        {
            nombre = nombre[..parentesis];
        }

        var partes = nombre.Split('.');
        var corto = tipo == 'T' || partes.Length < 2 ? partes[^1] : $"{partes[^2]}.{partes[^1]}";
        return QuitarAridad(corto);
    }

    private static string QuitarAridad(string nombre)
    {
        var resultado = new StringBuilder();
        foreach (var parte in nombre.Split('.'))
        {
            if (resultado.Length > 0)
            {
                resultado.Append('.');
            }
            var acento = parte.IndexOf('`', StringComparison.Ordinal);
            resultado.Append(acento < 0 ? parte : parte[..acento] + "<T>");
        }
        return resultado.ToString();
    }

    private static void Envolver(string etiqueta, XElement e, StringBuilder html)
    {
        html.Append('<').Append(etiqueta).Append('>');
        Escribir(e.Nodes(), html);
        html.Append("</").Append(etiqueta).Append('>');
    }

    private static void Codigo(string? texto, StringBuilder html)
    {
        if (!string.IsNullOrEmpty(texto))
        {
            html.Append("<code>").Append(Codificar(texto)).Append("</code>");
        }
    }

    // Only the essentials (&, <, >, "): the rest of the text, as is (also accents and apostrophes).
    private static string Codificar(string texto) => texto
        .Replace("&", "&amp;", StringComparison.Ordinal)
        .Replace("<", "&lt;", StringComparison.Ordinal)
        .Replace(">", "&gt;", StringComparison.Ordinal)
        .Replace("\"", "&quot;", StringComparison.Ordinal);

    // The line breaks and indentation of the XML are spaces in HTML: it collapses them.
    private static string EspaciosNormalizados(string html)
    {
        var resultado = new StringBuilder(html.Length);
        var espacio = false;
        foreach (var c in html)
        {
            if (char.IsWhiteSpace(c))
            {
                espacio = true;
                continue;
            }
            if (espacio && resultado.Length > 0)
            {
                resultado.Append(' ');
            }
            espacio = false;
            resultado.Append(c);
        }
        return resultado.ToString();
    }
}

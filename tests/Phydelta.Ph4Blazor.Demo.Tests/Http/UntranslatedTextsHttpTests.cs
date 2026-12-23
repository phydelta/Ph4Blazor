using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Phydelta.Ph4Blazor.Demo.Tests.Http;

/// <summary>
/// The whole demo in each language (#81): each page, in Static SSR, has no visible texts (not even <c>title</c>,
/// <c>placeholder</c>, <c>aria-label</c> or <c>alt</c>) with words of the other language. It is a heuristic: it looks for words
/// common and, in English, the letters specific to Spanish.
/// </summary>
/// <remarks>
/// The sample code (<c>pre</c>, <c>code</c>, <c>kbd</c>), the scripts and styles, nor what is
/// marked as another language (<c>lang</c>) or as not translatable (<c>translate="no"</c>, for proper names or data
/// that are deliberately not translated).
/// </remarks>
public sealed partial class UntranslatedTextsHttpTests(DemoFactory factory) : IClassFixture<DemoFactory>
{
    private static readonly HashSet<string> PalabrasEnCastellano = new(StringComparer.Ordinal)
    {
        "de", "del", "la", "las", "los", "el", "con", "para", "una", "uno", "por", "que", "sin", "como", "este", "esta",
        "estos", "estas", "se", "su", "sus", "al", "pero", "cuando", "desde", "hasta", "entre", "sobre", "cada", "todo",
        "todos", "otro", "otra", "ejemplo", "ejemplos", "pulsa", "elige", "abre", "cierra", "muestra", "puede", "hay", "son",
        "está", "están", "también", "más", "página", "botón", "menú",
    };

    private static readonly HashSet<string> PalabrasEnIngles = new(StringComparer.Ordinal)
    {
        "the", "and", "with", "you", "your", "this", "that", "from", "for", "of", "is", "are", "to", "it", "by", "an",
        "or", "not", "can", "will", "have", "here", "click", "check", "out", "page", "example", "when",
        "which", "its", "than", "into", "also", "only", "just", "more", "some", "use", "show", "shows",
    };

    /// <summary>Elements whose text is not checked: sample code, scripts and styles.</summary>
    private static readonly HashSet<string> SinMirar = new(StringComparer.OrdinalIgnoreCase)
    {
        "pre", "code", "kbd", "samp", "script", "style", "template", "svg", "noscript",
    };

    private static readonly string[] Atributos = ["title", "placeholder", "aria-label", "alt", "aria-description"];

    [GeneratedRegex(@"[\p{L}]+")]
    private static partial Regex Palabras();

    // Emails and URLs (example.com…) are not text in any language; nor are the proper names in the sample data
    // (surnames with accents, universities) that library components render where the page cannot mark them
    // with translate="no" (options of a Select, the LockScreenForm name…).
    private static readonly string[] NombresPropios =
    [
        "Pérez", "López", "María",
        "Massachusetts Institute of Technology", "California Institute of Technology", "University of Chicago",
    ];

    [GeneratedRegex(@"\S*@\S+|\b(?:https?://|www\.)\S+")]
    private static partial Regex CorreosYUrls();

    [GeneratedRegex(@"[áéíóúñÁÉÍÓÚÑ¿¡]")]
    private static partial Regex LetrasDelCastellano();

    private readonly DemoFactory _factory = factory;

    public static TheoryData<string, string> RutasPorIdioma()
    {
        var datos = new TheoryData<string, string>();
        foreach (var ruta in PaginasDeLaDemo.Rutas)
        {
            datos.Add(ruta, "en");
            datos.Add(ruta, "es");
        }
        return datos;
    }

    [Theory]
    [MemberData(nameof(RutasPorIdioma))]
    public async Task Get_Page_WithoutTextsFromOtherLanguage(string ruta, string idioma)
    {
        using var cliente = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        using var peticion = new HttpRequestMessage(HttpMethod.Get, $"/{ruta}?modo=ssr");
        peticion.Headers.AcceptLanguage.Clear();
        peticion.Headers.AcceptLanguage.ParseAdd(idioma);

        var respuesta = await cliente.SendAsync(peticion, TestContext.Current.CancellationToken);
        Assert.Equal(System.Net.HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var documento = await new HtmlParser().ParseDocumentAsync(html, TestContext.Current.CancellationToken);

        Assert.Equal(idioma, documento.DocumentElement.GetAttribute("lang"));
        var sinTraducir = TextosDelOtroIdioma(documento, idioma).Distinct().ToList();

        Assert.True(sinTraducir.Count == 0,
            $"/{ruta} en «{idioma}»: {sinTraducir.Count} textos en el otro idioma:\n" + string.Join('\n', sinTraducir.Select(t => "  «" + t + "»")));
    }

    /// <summary>The texts (of nodes and attributes) of <paramref name="documento"/> with words of the other language.</summary>
    internal static IEnumerable<string> TextosDelOtroIdioma(IDocument documento, string idioma)
    {
        if (documento.Title is { Length: > 0 } titulo && EsDelOtroIdioma(titulo, idioma))
        {
            yield return titulo;
        }

        foreach (var nodo in documento.Body!.GetDescendants())
        {
            if (nodo is IText texto && texto.ParentElement is { } padre && SeMira(padre, idioma)
                && Normalizar(texto.Data) is { Length: > 0 } contenido && EsDelOtroIdioma(contenido, idioma))
            {
                yield return Recortar(Normalizar(padre.TextContent));
            }
            else if (nodo is IElement elemento && SeMira(elemento, idioma))
            {
                foreach (var atributo in Atributos)
                {
                    if (elemento.GetAttribute(atributo) is { Length: > 0 } valor && EsDelOtroIdioma(valor, idioma))
                    {
                        yield return $"{atributo}=\"{Recortar(valor)}\"";
                    }
                }
            }
        }
    }

    private static bool SeMira(IElement elemento, string idioma)
    {
        for (var e = elemento; e is not null; e = e.ParentElement)
        {
            if (SinMirar.Contains(e.LocalName) || e.GetAttribute("translate") == "no")
            {
                return false;
            }
            if (e.GetAttribute("lang") is { Length: > 0 } lang)
            {
                return lang.Split('-')[0].Equals(idioma, StringComparison.OrdinalIgnoreCase);
            }
        }
        return true;
    }

    private static bool EsDelOtroIdioma(string texto, string idioma)
    {
        texto = CorreosYUrls().Replace(texto, " ");
        foreach (var nombre in NombresPropios)
        {
            texto = texto.Replace(nombre, " ", StringComparison.Ordinal);
        }
        if (idioma == "en" && LetrasDelCastellano().IsMatch(texto))
        {
            return true;
        }

        var palabras = idioma == "en" ? PalabrasEnCastellano : PalabrasEnIngles;
        var encontradas = Palabras().Matches(texto);
        // The lists are function words: a single one is not a sentence (the "Su" Sunday header of the calendar in
        // English with Linux's ICU data is not the Spanish "su"). Words in capitals do not count either
        // (acronyms, initials of an avatar such as "AL").
        return encontradas.Count > 1
            && encontradas.Any(p => !p.Value.All(char.IsUpper) && palabras.Contains(p.Value.ToLowerInvariant()));
    }

    private static string Normalizar(string texto) => string.Join(' ', texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Recortar(string texto) => texto.Length <= 120 ? texto : texto[..117] + "...";
}

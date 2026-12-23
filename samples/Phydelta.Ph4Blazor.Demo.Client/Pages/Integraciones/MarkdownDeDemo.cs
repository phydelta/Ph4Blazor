using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Integraciones;

/// <summary>
/// Minimal Markdown-to-HTML converter for the code editor's demo preview (#68): headings, paragraphs,
/// lists, quotes, code blocks, bold, italics, code, links, <c>[[enlaces internos]]</c> and <c>[@citas]</c>.
/// It escapes all the text before formatting. In a real application, use a full library (for example, Markdig).
/// </summary>
internal static partial class MarkdownDeDemo
{
    public static string ToHtml(string? markdown)
    {
        var html = new StringBuilder();
        var parrafo = new List<string>();
        string? lista = null;
        var enCodigo = false;
        var enCita = false;

        void CerrarParrafo()
        {
            if (parrafo.Count > 0)
            {
                html.Append("<p>").Append(Enlinea(string.Join(' ', parrafo))).Append("</p>\n");
                parrafo.Clear();
            }
        }

        void CerrarLista()
        {
            if (lista is not null)
            {
                html.Append("</").Append(lista).Append(">\n");
                lista = null;
            }
        }

        void CerrarCita()
        {
            if (enCita)
            {
                CerrarParrafo();
                html.Append("</blockquote>\n");
                enCita = false;
            }
        }

        foreach (var linea in (markdown ?? "").Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            if (linea.StartsWith("```", StringComparison.Ordinal))
            {
                CerrarParrafo();
                CerrarLista();
                CerrarCita();
                html.Append(enCodigo ? "</code></pre>\n" : "<pre><code>");
                enCodigo = !enCodigo;
                continue;
            }

            if (enCodigo)
            {
                html.Append(WebUtility.HtmlEncode(linea)).Append('\n');
                continue;
            }

            var texto = linea;
            if (texto.StartsWith('>'))
            {
                if (!enCita)
                {
                    CerrarParrafo();
                    CerrarLista();
                    html.Append("<blockquote>\n");
                    enCita = true;
                }

                parrafo.Add(texto.TrimStart('>').Trim());
                continue;
            }

            CerrarCita();
            if (string.IsNullOrWhiteSpace(texto))
            {
                CerrarParrafo();
                CerrarLista();
                continue;
            }

            if (Encabezado().Match(texto) is { Success: true } e)
            {
                CerrarParrafo();
                CerrarLista();
                var nivel = e.Groups[1].Length;
                html.Append($"<h{nivel}>").Append(Enlinea(e.Groups[2].Value)).Append($"</h{nivel}>\n");
                continue;
            }

            var item = Vineta().Match(texto);
            var numerado = Numerado().Match(texto);
            if (item.Success || numerado.Success)
            {
                CerrarParrafo();
                var tipo = item.Success ? "ul" : "ol";
                if (lista != tipo)
                {
                    CerrarLista();
                    html.Append('<').Append(tipo).Append(">\n");
                    lista = tipo;
                }

                var contenido = (item.Success ? item : numerado).Groups[1].Value;
                html.Append("<li>").Append(Enlinea(Tarea().Replace(contenido, m => m.Groups[1].Value == " " ? "☐ " : "☑ "))).Append("</li>\n");
                continue;
            }

            CerrarLista();
            parrafo.Add(texto.Trim());
        }

        CerrarParrafo();
        CerrarLista();
        CerrarCita();
        if (enCodigo)
        {
            html.Append("</code></pre>\n");
        }

        return html.ToString();
    }

    // Inline formatting, over the already escaped text.
    private static string Enlinea(string texto)
    {
        var s = WebUtility.HtmlEncode(texto);
        s = Codigo().Replace(s, "<code>$1</code>");
        s = EnlaceInterno().Replace(s, "<a href=\"#\" class=\"link-primary\">$1</a>");
        s = Cita().Replace(s, "<cite>$1</cite>");
        s = Enlace().Replace(s, m => $"<a href=\"{(m.Groups[2].Value.StartsWith("http", StringComparison.Ordinal) ? m.Groups[2].Value : "#")}\">{m.Groups[1].Value}</a>");
        s = Negrita().Replace(s, "<strong>$1</strong>");
        s = Cursiva().Replace(s, "<em>$1</em>");
        s = Etiqueta().Replace(s, "$1<span class=\"badge text-bg-secondary\">#$2</span>");
        return s;
    }

    [GeneratedRegex(@"^(#{1,6})\s+(.*)$")]
    private static partial Regex Encabezado();

    [GeneratedRegex(@"^\s*[-*+]\s+(.*)$")]
    private static partial Regex Vineta();

    [GeneratedRegex(@"^\s*\d+[.)]\s+(.*)$")]
    private static partial Regex Numerado();

    [GeneratedRegex(@"^\[( |x|X)\]\s+")]
    private static partial Regex Tarea();

    [GeneratedRegex(@"`([^`]+)`")]
    private static partial Regex Codigo();

    [GeneratedRegex(@"\[\[([^\]]+)\]\]")]
    private static partial Regex EnlaceInterno();

    [GeneratedRegex(@"\[@([^\]]+)\]")]
    private static partial Regex Cita();

    [GeneratedRegex(@"\[([^\]]+)\]\(([^)\s]+)\)")]
    private static partial Regex Enlace();

    [GeneratedRegex(@"\*\*([^*]+)\*\*")]
    private static partial Regex Negrita();

    [GeneratedRegex(@"(?<![*\w])[*_]([^*_]+)[*_](?![*\w])")]
    private static partial Regex Cursiva();

    [GeneratedRegex(@"(^|\s)#([\p{L}\p{N}_-]+)")]
    private static partial Regex Etiqueta();
}

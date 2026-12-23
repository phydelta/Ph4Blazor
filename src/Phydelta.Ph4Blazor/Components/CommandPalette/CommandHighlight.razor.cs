using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Text with the matches of a search highlighted (<c>&lt;mark&gt;</c>), ignoring case and diacritics
/// (depending on the culture). Used by <see cref="CommandPalette{TItem}"/> for the text of each item; in a
/// <see cref="CommandPalette{TItem}.ItemTemplate"/>, set it without <see cref="Query"/> and it takes the palette's query.
/// </summary>
/// <example>
/// <code>
/// &lt;CommandPalette TItem="Page" Search="SearchAsync"&gt;
///   &lt;ItemTemplate&gt;&lt;CommandHighlight Text="@context.Title" /&gt; &lt;small&gt;@context.Vault&lt;/small&gt;&lt;/ItemTemplate&gt;
/// &lt;/CommandPalette&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Each word of the query is highlighted separately ("nue pág" highlights "Nueva página"). Works in all render
/// modes, including <b>Static SSR</b> (markup only).</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the wrapping <c>&lt;span&gt;</c>; the class of the
/// <c>&lt;mark&gt;</c> comes from <see cref="Styling.IStyleProvider.CommandPaletteMark"/>.</para>
/// </remarks>
public partial class CommandHighlight
{
    internal const string QueryCascadeName = "Ph4CommandPaletteQuery";

    /// <summary>Text to display.</summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>Query to highlight. Without a value, the one of the <see cref="CommandPalette{TItem}"/> that contains it.</summary>
    [Parameter] public string? Query { get; set; }

    [CascadingParameter(Name = QueryCascadeName)] private string? CascadedQuery { get; set; }

    /// <summary>
    /// Splits <paramref name="text"/> into segments that match or not any word of <paramref name="query"/>.
    /// </summary>
    internal static List<(string Text, bool Match)> Split(string? text, string? query, CultureInfo culture)
    {
        var partes = new List<(string, bool)>();
        if (string.IsNullOrEmpty(text))
        {
            return partes;
        }

        var palabras = query?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
        if (palabras.Length == 0)
        {
            partes.Add((text, false));
            return partes;
        }

        var marcas = new bool[text.Length];
        foreach (var palabra in palabras)
        {
            var desde = 0;
            while (desde < text.Length)
            {
                var (indice, largo) = Find(text.AsSpan(desde), palabra, culture);
                if (indice < 0 || largo <= 0)
                {
                    break;
                }

                Array.Fill(marcas, true, desde + indice, largo);
                desde += indice + largo;
            }
        }

        var inicio = 0;
        for (var i = 1; i <= text.Length; i++)
        {
            if (i == text.Length || marcas[i] != marcas[inicio])
            {
                partes.Add((text[inicio..i], marcas[inicio]));
                inicio = i;
            }
        }
        return partes;
    }

    private static (int Index, int Length) Find(ReadOnlySpan<char> source, string value, CultureInfo culture)
    {
        try
        {
            var indice = culture.CompareInfo.IndexOf(source, value, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace, out var largo);
            return (indice, largo);
        }
        catch (ArgumentException)
        {
            // Invariant globalization without option support: ordinal case-insensitive comparison.
            return (source.IndexOf(value, StringComparison.OrdinalIgnoreCase), value.Length);
        }
    }
}

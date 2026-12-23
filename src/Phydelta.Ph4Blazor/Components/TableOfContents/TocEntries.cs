using System.Net;
using System.Text;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Utilities for the entries of a <see cref="TableOfContents"/>.
/// </summary>
public static class TocEntries
{
    // Anchor links that markdown generators put in headings ("#", "¶"): they are not part of the text.
    private static readonly string[] AnchorClasses = ["anchor", "header-anchor", "heading-anchor", "anchor-link"];

    // Elements whose content is not markup (or is not shown): they are skipped whole.
    private static readonly string[] RawTextElements = ["script", "style", "textarea", "template"];

    /// <summary>
    /// Extracts the headings (<c>h1</c>–<c>h6</c>) with <c>id</c> from HTML already generated (for example, from a
    /// markdown with automatic identifiers), in document order.
    /// </summary>
    /// <param name="html">HTML (a fragment or a page). With <see langword="null"/> or empty, no entries.</param>
    /// <returns>One entry per heading with <c>id</c> and text; the others are skipped.</returns>
    /// <remarks>
    /// <para>It does not run or interpret the HTML beyond what is necessary: it is a simple, tolerant reader (no
    /// dependencies) that does not fail on malformed markup. It skips comments and the content of <c>script</c>,
    /// <c>style</c>, <c>textarea</c> and <c>template</c>.</para>
    /// <para>The text is the heading without tags, with HTML entities decoded (<c>&amp;amp;</c>,
    /// <c>&amp;#233;</c>…) and consecutive spaces reduced to one. Anchor links added by the generators are removed
    /// (<c>a.anchor</c>, <c>.header-anchor</c>, <c>.heading-anchor</c>, <c>.anchor-link</c>, or those with
    /// <c>aria-hidden="true"</c>). If the heading has no <c>id</c>, the one of the first element inside it that has one is used
    /// (<c>&lt;h2&gt;&lt;a id="x"&gt;&lt;/a&gt;Title&lt;/h2&gt;</c>).</para>
    /// <para>Works in any render mode (it is .NET code, without JavaScript).</para>
    /// </remarks>
    public static IReadOnlyList<TocEntry> FromHtml(string? html)
    {
        if (string.IsNullOrEmpty(html))
        {
            return [];
        }

        var entries = new List<TocEntry>();
        var i = 0;
        while (i < html.Length)
        {
            var lt = html.IndexOf('<', i);
            if (lt < 0)
            {
                break;
            }

            if (string.CompareOrdinal(html, lt, "<!--", 0, 4) == 0)
            {
                i = SkipComment(html, lt);
                continue;
            }

            if (!TryReadTag(html, lt, out var tag))
            {
                i = lt + 1;
                continue;
            }

            i = tag.End;
            if (tag.Closing)
            {
                continue;
            }

            if (IsRawText(tag.Name))
            {
                i = SkipElement(html, tag.End, tag.Name, html.Length);
                continue;
            }

            if (HeadingLevel(tag.Name) is { } level && !tag.SelfClosing)
            {
                var close = FindClosing(html, tag.End, tag.Name, html.Length);
                if (close < 0)
                {
                    continue;
                }

                var (text, innerId) = ReadInner(html, tag.End, close);
                var id = tag.Id ?? innerId;
                if (!string.IsNullOrWhiteSpace(id) && text.Length > 0)
                {
                    entries.Add(new TocEntry(id, text, level));
                }
                i = close;
            }
        }

        return entries;
    }

    private static int? HeadingLevel(string name) =>
        name.Length == 2 && name[0] == 'h' && name[1] is >= '1' and <= '6' ? name[1] - '0' : null;

    private static bool IsRawText(string name) => Array.IndexOf(RawTextElements, name) >= 0;

    private static int SkipComment(string html, int start)
    {
        var end = html.IndexOf("-->", start + 4, StringComparison.Ordinal);
        return end < 0 ? html.Length : end + 3;
    }

    // Skips an element's content and its closing tag; without a closing tag, up to the limit.
    private static int SkipElement(string html, int from, string name, int limit)
    {
        var close = FindClosing(html, from, name, limit);
        if (close < 0)
        {
            return limit;
        }

        var gt = html.IndexOf('>', close);
        return gt < 0 || gt >= limit ? limit : gt + 1;
    }

    // Position of "</name" (case-insensitive) followed by ">", "/" or a space, before the limit; or -1.
    private static int FindClosing(string html, int from, string name, int limit)
    {
        var pattern = "</" + name;
        var i = from;
        while (i < limit)
        {
            var found = html.IndexOf(pattern, i, limit - i, StringComparison.OrdinalIgnoreCase);
            if (found < 0)
            {
                return -1;
            }

            var after = found + pattern.Length;
            if (after >= html.Length || html[after] == '>' || html[after] == '/' || char.IsWhiteSpace(html[after]))
            {
                return found;
            }
            i = after;
        }
        return -1;
    }

    // Plain text (without tags, entities decoded, spaces collapsed) and the id of the first inner element that has one.
    private static (string Text, string? InnerId) ReadInner(string html, int start, int end)
    {
        var raw = new StringBuilder();
        string? innerId = null;
        var i = start;
        while (i < end)
        {
            var c = html[i];
            if (c != '<')
            {
                raw.Append(c);
                i++;
                continue;
            }

            if (string.CompareOrdinal(html, i, "<!--", 0, 4) == 0)
            {
                i = Math.Min(SkipComment(html, i), end);
                continue;
            }

            if (!TryReadTag(html, i, out var tag) || tag.End > end)
            {
                raw.Append(c);
                i++;
                continue;
            }

            i = tag.End;
            if (tag.Closing)
            {
                continue;
            }

            if (innerId is null && !string.IsNullOrWhiteSpace(tag.Id))
            {
                innerId = tag.Id;
            }

            if (IsRawText(tag.Name) || (tag.Name == "a" && !tag.SelfClosing && tag.IsAnchorLink))
            {
                i = SkipElement(html, tag.End, tag.Name, end);
            }
            else if (tag.Name == "br")
            {
                raw.Append(' ');
            }
        }

        var decoded = WebUtility.HtmlDecode(raw.ToString());
        var text = new StringBuilder(decoded.Length);
        var space = false;
        foreach (var ch in decoded)
        {
            if (char.IsWhiteSpace(ch))
            {
                space = text.Length > 0;
                continue;
            }

            if (space)
            {
                text.Append(' ');
                space = false;
            }
            text.Append(ch);
        }

        return (text.ToString(), innerId);
    }

    // Reads a tag that starts at "<" (opening or closing, with attributes). Fails if it is not a tag or is not closed.
    private static bool TryReadTag(string html, int lt, out Tag tag)
    {
        tag = default;
        var i = lt + 1;
        var closing = i < html.Length && html[i] == '/';
        if (closing)
        {
            i++;
        }

        if (i >= html.Length || !char.IsAsciiLetter(html[i]))
        {
            return false;
        }

        var nameStart = i;
        while (i < html.Length && (char.IsAsciiLetterOrDigit(html[i]) || html[i] is '-' or ':'))
        {
            i++;
        }
        var name = html[nameStart..i].ToLowerInvariant();

        string? id = null;
        string? @class = null;
        string? ariaHidden = null;
        var selfClosing = false;
        while (i < html.Length)
        {
            var c = html[i];
            if (c == '>')
            {
                tag = new Tag(name, closing, selfClosing, i + 1, id, @class, ariaHidden);
                return true;
            }

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c == '/')
            {
                selfClosing = true;
                i++;
                continue;
            }

            selfClosing = false;
            var attrStart = i;
            while (i < html.Length && !char.IsWhiteSpace(html[i]) && html[i] is not ('=' or '>' or '/'))
            {
                i++;
            }
            if (i == attrStart)
            {
                i++; // Stray "=": ignored.
                continue;
            }

            var attrName = html[attrStart..i];
            while (i < html.Length && char.IsWhiteSpace(html[i]))
            {
                i++;
            }

            var value = "";
            if (i < html.Length && html[i] == '=')
            {
                i++;
                while (i < html.Length && char.IsWhiteSpace(html[i]))
                {
                    i++;
                }

                if (i < html.Length && html[i] is '"' or '\'')
                {
                    var quote = html[i];
                    var close = html.IndexOf(quote, i + 1);
                    if (close < 0)
                    {
                        return false;
                    }
                    value = html[(i + 1)..close];
                    i = close + 1;
                }
                else
                {
                    var valueStart = i;
                    while (i < html.Length && !char.IsWhiteSpace(html[i]) && html[i] != '>')
                    {
                        i++;
                    }
                    value = html[valueStart..i];
                }
            }

            value = WebUtility.HtmlDecode(value);
            if (attrName.Equals("id", StringComparison.OrdinalIgnoreCase))
            {
                id ??= value.Trim();
            }
            else if (attrName.Equals("class", StringComparison.OrdinalIgnoreCase))
            {
                @class ??= value;
            }
            else if (attrName.Equals("aria-hidden", StringComparison.OrdinalIgnoreCase))
            {
                ariaHidden ??= value;
            }
        }

        return false;
    }

    private readonly record struct Tag(
        string Name, bool Closing, bool SelfClosing, int End, string? Id, string? Class, string? AriaHidden)
    {
        public bool IsAnchorLink =>
            string.Equals(AriaHidden?.Trim(), "true", StringComparison.OrdinalIgnoreCase) ||
            (Class?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Any(c => Array.IndexOf(AnchorClasses, c.ToLowerInvariant()) >= 0) ?? false);
    }
}

using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Reading styles for long text and generated HTML (markdown, documentation), in the style of <c>prose</c> from
/// <i>Tailwind Typography</i>: it formats the elements without classes in its content.
/// </summary>
/// <example>
/// <code>
/// &lt;Prose Html="@htmlFromMarkdown" /&gt;
/// &lt;Prose Size="Size.Large"&gt;&lt;h1&gt;Title&lt;/h1&gt;&lt;p&gt;Text…&lt;/p&gt;&lt;/Prose&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Covers: maximum line width (about 70 characters, except with <see cref="FullWidth"/>), vertical rhythm, headings
/// <c>h1</c>–<c>h6</c> with anchors (the <c>.anchor</c>, <c>.header-anchor</c> or <c>.heading-anchor</c> links of the
/// usual generators appear when hovering over the heading, and headings with an <c>id</c> get a margin when jumped to),
/// paragraphs and links, lists, task lists (<c>.contains-task-list</c>/<c>.task-list-item</c> from Markdig and
/// GitHub), quotes, tables (with horizontal scrolling on narrow screens), <c>code</c> and <c>pre</c> blocks,
/// images and <c>figure</c>, <c>hr</c>, footnotes (<c>.footnotes</c>, <c>.footnote-ref</c>) and <c>kbd</c>. The
/// colors come from the theme variables, so they adapt on their own to light and dark mode.</para>
/// <para>Code highlighting is done by the application. The container's styles have low specificity
/// (<c>:where()</c>), so Prism's classes (<c>language-*</c>, which the theme may bring) or highlight.js
/// (<c>.hljs</c>) take precedence over them. The same goes for any class the content brings.</para>
/// <para>The classes come from <see cref="IStyleProvider.Prose"/>; the rules are in the theme stylesheets.</para>
/// <para>Render modes: markup and CSS only, without JavaScript or events; it works the same in Static SSR, in
/// prerendering and with interactivity.</para>
/// </remarks>
public partial class Prose
{
    /// <summary>Content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// HTML that is already generated and is painted as is after <see cref="ChildContent"/> (as <see cref="MarkupString"/>).
    /// <b>It is not sanitized</b>: if it comes from the user, clean it first (for example with the safe mode of the markdown
    /// generator or an HTML sanitizer) to prevent XSS.
    /// </summary>
    [Parameter] public string? Html { get; set; }

    /// <summary>Text size: <see cref="Phydelta.Ph4Blazor.Size.Small"/>, normal (default), or <see cref="Phydelta.Ph4Blazor.Size.Large"/>.</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>No maximum line width: it takes the whole container.</summary>
    [Parameter] public bool FullWidth { get; set; }
}

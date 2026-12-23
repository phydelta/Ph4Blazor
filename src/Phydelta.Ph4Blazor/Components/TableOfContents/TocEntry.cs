namespace Phydelta.Ph4Blazor;

/// <summary>
/// Entry of a <see cref="TableOfContents"/>: a heading of the document with its <c>id</c>, its text, and its level
/// (<c>2</c> for an <c>&lt;h2&gt;</c>).
/// </summary>
/// <param name="Id">Id of the heading on the page (without <c>#</c>): the index link points to it.</param>
/// <param name="Text">Text of the link (plain text, no HTML).</param>
/// <param name="Level">Level of the heading, from <c>1</c> (<c>h1</c>) to <c>6</c> (<c>h6</c>).</param>
/// <remarks>It can be created by hand or taken from HTML generated with <see cref="TocEntries.FromHtml(string)"/>.</remarks>
public sealed record TocEntry(string Id, string Text, int Level);

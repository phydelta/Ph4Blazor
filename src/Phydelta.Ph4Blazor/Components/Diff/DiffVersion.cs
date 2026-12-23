namespace Phydelta.Ph4Blazor;

/// <summary>
/// Data of a version of a text for the header of its column in <see cref="DiffView"/> or <see cref="MergeView"/>:
/// title, author and date (e.g. a revision in the history of a page).
/// </summary>
/// <example><c>new DiffVersion { Title = "Revision 12", Author = "Ana", Date = revision.Date }</c></example>
public sealed record DiffVersion
{
    /// <summary>Title of the column; without a value, the default localized title ("Original", "Modified" (es: "Modificado"), "Base"…).</summary>
    public string? Title { get; init; }

    /// <summary>Author of the version.</summary>
    public string? Author { get; init; }

    /// <summary>Date of the version; the default header shows it with the <c>g</c> format of the current culture.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Short description (revision message, reason for the change…), below the author and the date.</summary>
    public string? Description { get; init; }
}

/// <summary>Context of <c>HeaderTemplate</c> in <see cref="DiffView"/> and <see cref="MergeView"/>: the header of a column.</summary>
/// <param name="Column">Column of the header.</param>
/// <param name="Title">Title: that of <paramref name="Version"/> or the default localized one.</param>
/// <param name="Version">Data of the version of that column, if given.</param>
public sealed record DiffHeaderContext(DiffColumn Column, string Title, DiffVersion? Version);

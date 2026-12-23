namespace Phydelta.Ph4Blazor;

/// <summary>Item of <see cref="Breadcrumb.Items"/>: text and optional URL.</summary>
/// <param name="Text">Visible text.</param>
/// <param name="Href">Link URL; without it, the item is text. The last item is never a link.</param>
public sealed record BreadcrumbItemModel(string Text, string? Href = null);

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Result group of <see cref="SearchBox{TItem}"/> (e.g. "Products",
/// "Members", "Files"…).
/// </summary>
/// <typeparam name="TItem">Type of the results.</typeparam>
/// <param name="Title">Title of the group; <see langword="null"/> to paint no header.</param>
/// <param name="Items">Results of the group, in order.</param>
public sealed record SearchResultGroup<TItem>(string? Title, IReadOnlyList<TItem> Items);

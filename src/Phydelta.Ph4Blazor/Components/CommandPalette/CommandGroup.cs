namespace Phydelta.Ph4Blazor;

/// <summary>
/// Group of items of <see cref="CommandPalette{TItem}"/> (e.g. "Pages", "Actions").
/// </summary>
/// <typeparam name="TItem">Type of the items.</typeparam>
/// <param name="Title">Group title; <see langword="null"/> to not render a header.</param>
/// <param name="Items">Items of the group, in order.</param>
public sealed record CommandGroup<TItem>(string? Title, IReadOnlyList<TItem> Items);

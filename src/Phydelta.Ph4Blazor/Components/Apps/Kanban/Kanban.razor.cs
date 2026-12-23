using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Kanban board (#42): columns side by side, each with its title, the number of cards and a list of cards that can be
/// reordered and moved to another column by dragging them (mouse, pen or touch) or with the keyboard.
/// </summary>
/// <typeparam name="TColumn">Type of the columns (a status, a stage…).</typeparam>
/// <typeparam name="TItem">Type of the cards.</typeparam>
/// <remarks>
/// <para>Each column is a <see cref="SortableList{TItem}"/> of the same group, so the board inherits its behavior
/// (ADR-008): it is <b>controlled</b>, it does not change the collections; it paints the provisional position while
/// dragging and, on drop, raises <see cref="OnItemMoved"/> once. The consumer applies the move (for example with
/// <see cref="KanbanItemMovedEventArgs{TColumn, TItem}.ApplyTo(IList{TItem}, IList{TItem})"/>).</para>
/// <code>
/// &lt;Kanban TColumn="Stage" TItem="Card" Columns="stages" ColumnItems="s =&gt; s.Cards" ColumnTitle="s =&gt; s.Name"
///         ItemLabel="c =&gt; c.Title" OnItemMoved="e =&gt; e.ApplyTo(e.FromColumn.Cards, e.ToColumn.Cards)"&gt;
///   &lt;ItemTemplate&gt;@context.Title&lt;/ItemTemplate&gt;
/// &lt;/Kanban&gt;
/// </code>
/// <para>Render modes: dragging and the keyboard require interactivity. In Static SSR the board is painted with the
/// cards in their order, without focus or JS (like <see cref="SortableList{TItem}"/>), and the prerender gives the same
/// markup as the interactive render.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the board (<c>role="region"</c>).</para>
/// </remarks>
public partial class Kanban<TColumn, TItem>
{
    private readonly string _idBase = ElementIds.Next("kanban");

    /// <summary>Columns of the board, in order.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<TColumn> Columns { get; set; } = default!;

    /// <summary>
    /// Cards of a column, in order. The consumer keeps them and applies the moves; to use
    /// <see cref="KanbanItemMovedEventArgs{TColumn, TItem}.ApplyTo(IList{TItem}, IList{TItem})"/>, keep them in mutable lists
    /// (<see cref="List{T}"/>).
    /// </summary>
    [Parameter, EditorRequired] public Func<TColumn, IReadOnlyList<TItem>> ColumnItems { get; set; } = default!;

    /// <summary>Template of a card (inside the card frame of the theme).</summary>
    [Parameter, EditorRequired] public RenderFragment<TItem> ItemTemplate { get; set; } = default!;

    /// <summary>Title of a column. Without it, <see cref="object.ToString"/> of the column.</summary>
    [Parameter] public Func<TColumn, string>? ColumnTitle { get; set; }

    /// <summary>
    /// Stable and unique key of a column (<c>@key</c>). Without it, the column itself: give one if two columns can be equal
    /// (records with value equality).
    /// </summary>
    [Parameter] public Func<TColumn, object>? ColumnKey { get; set; }

    /// <summary>Stable and unique key of a card (<c>@key</c>). Without it, the card itself.</summary>
    [Parameter] public Func<TItem, object>? ItemKey { get; set; }

    /// <summary>
    /// Name of a card for the screen reader announcements while moving it ("Card {0} moved to …"). Without it,
    /// <see cref="object.ToString"/>.
    /// </summary>
    [Parameter] public Func<TItem, string>? ItemLabel { get; set; }

    /// <summary>What goes on the right of a column's title (a menu, a button to add a card…).</summary>
    [Parameter] public RenderFragment<TColumn>? ColumnHeaderContent { get; set; }

    /// <summary>What goes under the cards of a column (a button or a form to add one…).</summary>
    [Parameter] public RenderFragment<TColumn>? ColumnFooterContent { get; set; }

    /// <summary>Whether the number of cards is shown next to each title (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowCount { get; set; } = true;

    /// <summary>
    /// Whether the cards are only dragged by a <see cref="SortableHandle"/> placed in <see cref="ItemTemplate"/>
    /// (see <see cref="SortableList{TItem}.Handle"/>).
    /// </summary>
    [Parameter] public bool Handle { get; set; }

    /// <summary>Whether no card can be moved.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Cards that cannot be moved.</summary>
    [Parameter] public Func<TItem, bool>? ItemDisabled { get; set; }

    /// <summary>Accessible name of the board. Without it, the localized text (<see cref="Ph4TextKeys.KanbanLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Raised once when a card is dropped in another position of its column or in another column. It is not raised if
    /// the card returns to its place or the move is cancelled.
    /// </summary>
    [Parameter] public EventCallback<KanbanItemMovedEventArgs<TColumn, TItem>> OnItemMoved { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Columns);
        ArgumentNullException.ThrowIfNull(ColumnItems);
    }

    private string TitleOf(TColumn columna) => ColumnTitle?.Invoke(columna) ?? columna?.ToString() ?? string.Empty;

    private object ColumnKeyOf(TColumn columna) => ColumnKey?.Invoke(columna) ?? (object?)columna ?? string.Empty;

    private Task OnSortableEnd(SortableEventArgs<TItem> e)
    {
        if (e.IsSameList && e.OldIndex == e.NewIndex)
        {
            return Task.CompletedTask;
        }

        return OnItemMoved.InvokeAsync(new KanbanItemMovedEventArgs<TColumn, TItem>(
            e.Item, (TColumn)e.FromData!, (TColumn)e.ToData!, e.OldIndex, e.NewIndex, e.IsSameList));
    }
}

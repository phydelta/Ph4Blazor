using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Inbox of an email application (#42): one row per message with a check box, star, sender, subject with the start of
/// the text, attachment mark and date; the unread ones in bold.
/// </summary>
/// <typeparam name="TItem">Type of the messages.</typeparam>
/// <remarks>
/// <para>The data comes from the accessors <c>Item*</c>. The list is controlled: the selection
/// (<c>@bind-SelectedItems</c>) and the star (<see cref="OnStarredChanged"/>) are changed by the consumer.</para>
/// <para>The date is the short time (<c>t</c>) if it is from the current day (according to the <see cref="TimeProvider"/>
/// registered, in the offset of the date itself) and the short date (<c>d</c>) otherwise, both with the culture of a
/// <see cref="Ph4Culture"/> or the current one. <see cref="DateFormatter"/> replaces it.</para>
/// <para>Render modes: in Static SSR the links of <see cref="ItemHref"/> work; the check boxes, the stars and the rows
/// that only have <see cref="OnItemClick"/> are rendered disabled.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container.</para>
/// </remarks>
public partial class EmailList<TItem>
{
    [Inject] private TimeProvider TimeProvider { get; set; } = default!;

    /// <summary>The messages, in the order they are shown.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = default!;

    /// <summary>Sender of a message (name or address).</summary>
    [Parameter, EditorRequired] public Func<TItem, string> ItemSender { get; set; } = default!;

    /// <summary>Subject of a message.</summary>
    [Parameter] public Func<TItem, string?>? ItemSubject { get; set; }

    /// <summary>Start of the text of a message, after the subject.</summary>
    [Parameter] public Func<TItem, string?>? ItemPreview { get; set; }

    /// <summary>Date of a message.</summary>
    [Parameter] public Func<TItem, DateTimeOffset?>? ItemDate { get; set; }

    /// <summary>Whether a message is unread (bold and announced as such).</summary>
    [Parameter] public Func<TItem, bool>? ItemUnread { get; set; }

    /// <summary>Whether a message is starred. Without it, there is no star column.</summary>
    [Parameter] public Func<TItem, bool>? ItemStarred { get; set; }

    /// <summary>Whether a message has attachments (paper clip).</summary>
    [Parameter] public Func<TItem, bool>? ItemHasAttachments { get; set; }

    /// <summary>Avatar image of the sender. With it (or with <see cref="ShowAvatars"/>) each row has an avatar.</summary>
    [Parameter] public Func<TItem, string?>? ItemAvatarSrc { get; set; }

    /// <summary>Whether each row has the avatar of the sender (initials if there is no <see cref="ItemAvatarSrc"/>).</summary>
    [Parameter] public bool ShowAvatars { get; set; }

    /// <summary>Destination of a message (a link; also in Static SSR). Validate it if it comes from outside (no <c>javascript:</c>).</summary>
    [Parameter] public Func<TItem, string?>? ItemHref { get; set; }

    /// <summary>Stable and unique key of a message (<c>@key</c> and selection). Without it, the message itself.</summary>
    [Parameter] public Func<TItem, object>? ItemKey { get; set; }

    /// <summary>Raised when a message is opened (click on its row).</summary>
    [Parameter] public EventCallback<TItem> OnItemClick { get; set; }

    /// <summary>Raised when the star of a message is clicked, with its new state.</summary>
    [Parameter] public EventCallback<EmailStarredChangedEventArgs<TItem>> OnStarredChanged { get; set; }

    /// <summary>Whether the rows have a check box, and the toolbar one to select all.</summary>
    [Parameter] public bool Selectable { get; set; }

    /// <summary>Selected messages (<c>@bind-SelectedItems</c>).</summary>
    [Parameter] public IReadOnlyCollection<TItem>? SelectedItems { get; set; }

    /// <summary>Raised when the selection changes.</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Actions of the toolbar, after the check box to select all (archive, delete, refresh…).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Text without messages. Without it, the localized one (<see cref="Ph4TextKeys.EmailEmpty"/>).</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Content without messages; replaces <see cref="EmptyText"/>.</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Formats the date of a row; replaces the default format.</summary>
    [Parameter] public Func<DateTimeOffset, string>? DateFormatter { get; set; }

    /// <summary>Accessible name of the list. Without it, the localized one (<see cref="Ph4TextKeys.EmailListLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the check box to select all. Without it, the localized one (<see cref="Ph4TextKeys.EmailSelectAll"/>).</summary>
    [Parameter] public string? SelectAllLabel { get; set; }

    /// <summary>Accessible name of the star buttons. Without it, the localized one (<see cref="Ph4TextKeys.EmailStar"/>).</summary>
    [Parameter] public string? StarLabel { get; set; }

    /// <summary>Hidden text before the subject of the unread ones. Without it, the localized one (<see cref="Ph4TextKeys.EmailUnread"/>).</summary>
    [Parameter] public string? UnreadText { get; set; }

    /// <summary>Name of the attachment mark. Without it, the localized one (<see cref="Ph4TextKeys.EmailAttachments"/>).</summary>
    [Parameter] public string? AttachmentsText { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Items);
        ArgumentNullException.ThrowIfNull(ItemSender);
    }

    private object KeyOf(TItem item) => ItemKey?.Invoke(item) ?? (object?)item ?? string.Empty;

    private bool IsSelected(TItem item)
    {
        if (SelectedItems is null || SelectedItems.Count == 0)
        {
            return false;
        }

        var clave = KeyOf(item);
        return SelectedItems.Any(s => Equals(KeyOf(s), clave));
    }

    private string FormatDate(DateTimeOffset fecha)
    {
        if (DateFormatter is not null)
        {
            return DateFormatter(fecha);
        }

        var hoy = TimeProvider.GetUtcNow().ToOffset(fecha.Offset).Date;
        return fecha.Date == hoy ? fecha.ToString("t", Culture) : fecha.ToString("d", Culture);
    }

    private Task ToggleAllAsync(ChangeEventArgs e) =>
        SelectedItemsChanged.InvokeAsync(e.Value is true ? [.. Items] : []);

    private Task ToggleAsync(TItem item, ChangeEventArgs e)
    {
        var clave = KeyOf(item);
        var seleccion = (SelectedItems ?? []).Where(s => !Equals(KeyOf(s), clave)).ToList();
        if (e.Value is true)
        {
            seleccion.Add(item);
        }

        return SelectedItemsChanged.InvokeAsync(seleccion);
    }
}

/// <summary>Data of <see cref="EmailList{TItem}.OnStarredChanged"/>: the message and its new state.</summary>
/// <typeparam name="TItem">Type of the messages.</typeparam>
/// <param name="Item">The message.</param>
/// <param name="Starred">Whether it becomes starred.</param>
public sealed record EmailStarredChangedEventArgs<TItem>(TItem Item, bool Starred);

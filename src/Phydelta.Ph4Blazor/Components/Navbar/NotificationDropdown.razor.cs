using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Notification bell of the top bar: a
/// <see cref="Dropdown"/> with an icon and a card with the list of <see cref="NotificationItem"/>, the "mark all as read"
/// button, the "…" of each notification to mark it as read or unread, and the link to the history.
/// </summary>
/// <remarks>
/// <para>The component does not change the notifications (the parameters are not modified): it notifies with
/// <see cref="OnReadChanged"/> and <see cref="OnMarkAllAsRead"/>, and the consumer updates <see cref="Items"/>. The
/// buttons are only painted if there is a handler. <see cref="ItemTemplate"/> replaces the avatar and the texts of each
/// notification (the frame with <c>read</c>/<c>unread</c> and the actions are kept).</para>
/// <para><b>Render modes</b>: the dropdown requires interactivity, like <see cref="Dropdown"/>. In <b>Static
/// SSR</b> the bell is a <b>link</b> to <see cref="HistoryHref"/> (the notifications page) or, without it, a
/// <b>disabled</b> button; no JavaScript is loaded. In <b>prerendering</b> the markup is the interactive one and the menu opens
/// as soon as interactivity is available.</para>
/// <para>Accessibility: the button has <c>aria-label</c> with the number of unread notifications
/// (<see cref="UnreadText"/>), <c>aria-haspopup</c> and <c>aria-expanded</c>; the menu is a <c>role="dialog"</c> with the
/// name of <see cref="Title"/>. Escape closes it and returns focus to the bell; a click inside does not close it.</para>
/// <para>Inside <see cref="NavbarIcons"/> it is wrapped in its <c>&lt;li class="nav-item dropdown"&gt;</c> and uses the
/// small icon in the slim bar. <see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container
/// of the <see cref="Dropdown"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;NotificationDropdown Items="notices" HistoryHref="notifications"
///                       OnReadChanged="e =&gt; Mark(e.Item, e.IsRead)" OnMarkAllAsRead="MarkAll" /&gt;
/// </code>
/// </example>
public partial class NotificationDropdown
{
    private IReadOnlyList<NotificationItem> _items = [];

    [CascadingParameter] private NavbarIcons? Icons { get; set; }

    /// <summary>Notifications, in the order they are shown.</summary>
    [Parameter] public IEnumerable<NotificationItem>? Items { get; set; }

    /// <summary>
    /// Template for the content of each notification (replaces the default avatar and texts).
    /// </summary>
    [Parameter] public RenderFragment<NotificationItem>? ItemTemplate { get; set; }

    /// <summary>Raised when a notification is marked as read or unread from its "…" menu.</summary>
    [Parameter] public EventCallback<NotificationReadChangedEventArgs> OnReadChanged { get; set; }

    /// <summary>Raised with "mark all as read" (the button only appears if there is any unread one).</summary>
    [Parameter] public EventCallback OnMarkAllAsRead { get; set; }

    /// <summary>
    /// Notifications page: link in the footer and, in Static SSR, target of the bell (which cannot open the menu).
    /// </summary>
    [Parameter] public string? HistoryHref { get; set; }

    /// <summary>Whether the menu is open. Supports <c>@bind-Open</c>.</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Raised when the menu opens or closes.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Card title (and accessible name of the menu). Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsTitle"/>).</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Accessible name of the bell (and its <c>title</c>). Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Format of the number of unread notifications added to the bell's accessible name (<c>{0}</c> is the
    /// number).
    ///. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsUnread"/>).</summary>
    [Parameter] public string? UnreadText { get; set; }

    /// <summary>Text of the button that marks all as read. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsMarkAll"/>).</summary>
    [Parameter] public string? MarkAllText { get; set; }

    /// <summary>Text of the action on an unread notification. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsMarkAsRead"/>).</summary>
    [Parameter] public string? MarkAsReadText { get; set; }

    /// <summary>Text of the action on a read notification. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsMarkAsUnread"/>).</summary>
    [Parameter] public string? MarkAsUnreadText { get; set; }

    /// <summary>Accessible name of the "…" button of each notification. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsActions"/>).</summary>
    [Parameter] public string? ActionsLabel { get; set; }

    /// <summary>Text when there are no notifications (if <see cref="EmptyContent"/> is not given). Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsEmpty"/>).</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Content when there are no notifications.</summary>
    [Parameter] public RenderFragment? EmptyContent { get; set; }

    /// <summary>Text of the history link. Without a value, the localized text (<see cref="Ph4TextKeys.NotificationsHistory"/>).</summary>
    [Parameter] public string? HistoryText { get; set; }

    /// <summary>Content of the footer (replaces the history link).</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>Icon of the bell (default, Feather's <c>bell</c>).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Small icon for the slim bar. If not given, that of the containing <see cref="NavbarIcons"/>.</summary>
    [Parameter] public bool? Slim { get; set; }

    /// <summary>Number of unread notifications.</summary>
    public int UnreadCount => _items.Count(i => !i.IsRead);

    private bool IsSlim => Slim ?? Icons?.IsSlim ?? false;

    private string TitleOrDefault => Title ?? GetText(Ph4TextKeys.NotificationsTitle);

    private string AriaLabelOrDefault => AriaLabel ?? GetText(Ph4TextKeys.NotificationsAriaLabel);

    private string ActionsLabelOrDefault => ActionsLabel ?? GetText(Ph4TextKeys.NotificationsActions);

    private string ToggleLabel => UnreadCount > 0
        ? $"{AriaLabelOrDefault} ({string.Format(Culture, UnreadText ?? GetText(Ph4TextKeys.NotificationsUnread), UnreadCount)})"
        : AriaLabelOrDefault;

    /// <inheritdoc />
    protected override void OnParametersSet() => _items = Items as IReadOnlyList<NotificationItem> ?? Items?.ToList() ?? [];
}

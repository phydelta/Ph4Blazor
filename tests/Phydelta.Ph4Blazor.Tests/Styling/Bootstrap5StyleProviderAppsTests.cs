using Phydelta.Ph4Blazor.Styling;
using Phydelta.Ph4Blazor.Themes.Phoenix;

namespace Phydelta.Ph4Blazor.Tests.Styling;

// Classes of the app components (#42): Kanban, Chat, EmojiPicker, Email* and FileManager.
public class Bootstrap5StyleProviderAppsTests
{
    private readonly Bootstrap5StyleProvider _bootstrap = new();
    private readonly PhoenixStyleProvider _phoenix = new();

    [Fact]
    public void Kanban_Parts_OwnClasses()
    {
        Assert.Equal("p4b-kanban", _bootstrap.Kanban());
        Assert.Equal("p4b-kanban-column", _bootstrap.KanbanColumn());
        Assert.Equal("p4b-kanban-column-body", _bootstrap.KanbanColumnBody());
        Assert.Equal("p4b-kanban-item", _bootstrap.KanbanItem());
        Assert.Equal("p4b-kanban-column-footer", _bootstrap.KanbanColumnFooter());
        Assert.StartsWith("p4b-kanban-column-header", _bootstrap.KanbanColumnHeader(), StringComparison.Ordinal);
    }

    [Fact]
    public void KanbanColumnCount_IsPillBadge()
    {
        Assert.Contains("badge", _bootstrap.KanbanColumnCount(), StringComparison.Ordinal);
        Assert.Contains("rounded-pill", _bootstrap.KanbanColumnCount(), StringComparison.Ordinal);
    }

    [Fact]
    public void Chat_Structure_OwnClasses()
    {
        Assert.Equal("p4b-chat", _bootstrap.Chat());
        Assert.Equal("p4b-chat-sidebar", _bootstrap.ChatSidebar());
        Assert.Equal("p4b-chat-main", _bootstrap.ChatMain());
        Assert.Equal("p4b-chat-thread", _bootstrap.ChatThread());
        Assert.Equal("p4b-chat-separator", _bootstrap.ChatSeparator());
    }

    [Fact]
    public void ChatConversation_ActiveAndUnread_ClassesByState()
    {
        Assert.DoesNotContain(" active", _bootstrap.ChatConversation(), StringComparison.Ordinal);
        Assert.EndsWith(" active", _bootstrap.ChatConversation(active: true), StringComparison.Ordinal);
        Assert.Contains("fw-bold", _bootstrap.ChatConversationName(unread: true), StringComparison.Ordinal);
        Assert.Contains("fw-semibold", _bootstrap.ChatConversationName(), StringComparison.Ordinal);
        Assert.DoesNotContain("fw-bold", _bootstrap.ChatConversationName(), StringComparison.Ordinal);
        Assert.Contains("text-body", _bootstrap.ChatConversationPreview(unread: true), StringComparison.Ordinal);
    }

    [Fact]
    public void ChatMessage_OwnAndOthers_AlignsAndBubble()
    {
        Assert.Contains("justify-content-end", _bootstrap.ChatMessage(own: true), StringComparison.Ordinal);
        Assert.DoesNotContain("justify-content-end", _bootstrap.ChatMessage(), StringComparison.Ordinal);
        Assert.Equal("p4b-chat-bubble", _bootstrap.ChatMessageBubble());
        Assert.Equal("p4b-chat-bubble p4b-chat-bubble-own", _bootstrap.ChatMessageBubble(own: true));
        Assert.Contains("align-items-end", _bootstrap.ChatMessageBody(own: true), StringComparison.Ordinal);
        Assert.Contains("align-items-start", _bootstrap.ChatMessageBody(), StringComparison.Ordinal);
    }

    [Fact]
    public void EmojiPicker_Parts_OwnClasses()
    {
        Assert.Equal("p4b-emoji-picker-toggle", _bootstrap.EmojiPickerToggle());
        Assert.StartsWith("p4b-emoji-picker", _bootstrap.EmojiPickerMenu(), StringComparison.Ordinal);
        Assert.Equal("p4b-emoji-picker-grid", _bootstrap.EmojiPickerGrid());
        Assert.Equal("p4b-emoji-picker-item", _bootstrap.EmojiPickerItem());
    }

    [Fact]
    public void EmailListItem_UnreadAndSelected_AddsClasses()
    {
        Assert.Equal("p4b-email-item d-flex align-items-center gap-2", _bootstrap.EmailListItem());
        Assert.Contains("p4b-email-item-unread", _bootstrap.EmailListItem(unread: true), StringComparison.Ordinal);
        Assert.Contains("p4b-email-item-selected", _bootstrap.EmailListItem(selected: true), StringComparison.Ordinal);
        Assert.Equal("p4b-email-star", _bootstrap.EmailListStar());
        Assert.Equal("p4b-email-star p4b-email-star-on", _bootstrap.EmailListStar(starred: true));
    }

    [Fact]
    public void EmailView_Parts_OwnClasses()
    {
        Assert.Equal("p4b-email-list", _bootstrap.EmailList());
        Assert.Equal("p4b-email-view", _bootstrap.EmailView());
        Assert.Equal("p4b-email-view-body", _bootstrap.EmailViewBody());
        Assert.StartsWith("p4b-email-attachment", _bootstrap.EmailAttachment(), StringComparison.Ordinal);
    }

    [Fact]
    public void FileManager_ViewOrderAndSelection_ClassesByState()
    {
        Assert.Equal("p4b-file-manager", _bootstrap.FileManager());
        Assert.DoesNotContain(" active", _bootstrap.FileManagerViewButton(), StringComparison.Ordinal);
        Assert.EndsWith(" active", _bootstrap.FileManagerViewButton(active: true), StringComparison.Ordinal);
        Assert.Equal("p4b-file-tile", _bootstrap.FileManagerTile());
        Assert.Equal("p4b-file-tile p4b-file-tile-selected", _bootstrap.FileManagerTile(selected: true));
        Assert.Equal(string.Empty, _bootstrap.FileManagerRow());
        Assert.Equal("table-active", _bootstrap.FileManagerRow(selected: true));
        Assert.Equal("p4b-file-sort", _bootstrap.FileManagerSortButton());
        Assert.Equal("p4b-file-sort active", _bootstrap.FileManagerSortButton(active: true));
        Assert.Contains("text-warning", _bootstrap.FileManagerTileIcon(folder: true), StringComparison.Ordinal);
        Assert.DoesNotContain("text-warning", _bootstrap.FileManagerTileIcon(), StringComparison.Ordinal);
    }

    [Fact]
    public void Phoenix_InheritsAppsClasses()
    {
        Assert.Equal(_bootstrap.Kanban(), _phoenix.Kanban());
        Assert.Equal(_bootstrap.ChatMessageBubble(own: true), _phoenix.ChatMessageBubble(own: true));
        Assert.Equal(_bootstrap.EmailListItem(true, true), _phoenix.EmailListItem(true, true));
        Assert.Equal(_bootstrap.FileManagerTile(true), _phoenix.FileManagerTile(true));
    }
}

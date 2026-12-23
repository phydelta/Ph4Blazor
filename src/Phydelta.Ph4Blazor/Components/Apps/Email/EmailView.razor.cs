using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// An open email message (#42): actions, subject, sender with avatar and address, recipients, date, body, attachments
/// (<see cref="EmailAttachment"/>) and a footer (reply, forward…).
/// </summary>
/// <remarks>
/// <para>The body (<see cref="ChildContent"/>) is the consumer's: for HTML from outside, sanitize it before rendering it
/// as <see cref="MarkupString"/>, and put it in a <see cref="Prose"/> if it has headings, lists or tables.</para>
/// <para>Render modes: markup only; the same in all modes (the actions are the consumer's).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <c>&lt;article&gt;</c>.</para>
/// </remarks>
public partial class EmailView
{
    private readonly string _tituloId = ElementIds.Next("email");

    /// <summary>Subject. <see cref="SubjectContent"/> takes priority.</summary>
    [Parameter] public string? Subject { get; set; }

    /// <summary>Subject with markup (labels, badges…); replaces <see cref="Subject"/>.</summary>
    [Parameter] public RenderFragment? SubjectContent { get; set; }

    /// <summary>Name of the sender.</summary>
    [Parameter] public string? Sender { get; set; }

    /// <summary>Address of the sender, between angle brackets after the name.</summary>
    [Parameter] public string? SenderAddress { get; set; }

    /// <summary>Avatar image of the sender. Without it, the initials of <see cref="Sender"/>.</summary>
    [Parameter] public string? AvatarSrc { get; set; }

    /// <summary>Recipients as they are shown ("me, Laura Ortega").</summary>
    [Parameter] public string? Recipients { get; set; }

    /// <summary>
    /// Moment of the message: rendered in a <c>&lt;time datetime="…"&gt;</c> and, without <see cref="Date"/>, with the
    /// culture's general format (<c>g</c>).
    /// </summary>
    [Parameter] public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Date as it is shown; takes priority over the text of <see cref="Timestamp"/>.</summary>
    [Parameter] public string? Date { get; set; }

    /// <summary>Body of the message.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Actions over the message, above the subject (back, archive, delete…).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>The <see cref="EmailAttachment"/> entries. With them, an "Attachments" section after the body.</summary>
    [Parameter] public RenderFragment? Attachments { get; set; }

    /// <summary>What goes at the end (reply, forward…).</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>Text before <see cref="Recipients"/>. Without it, the localized one (<see cref="Ph4TextKeys.EmailTo"/>).</summary>
    [Parameter] public string? ToText { get; set; }

    /// <summary>Title of the attachments. Without it, the localized one (<see cref="Ph4TextKeys.EmailAttachments"/>).</summary>
    [Parameter] public string? AttachmentsText { get; set; }
}

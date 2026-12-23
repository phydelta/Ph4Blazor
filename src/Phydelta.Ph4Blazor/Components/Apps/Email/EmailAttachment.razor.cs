using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Attachment of an <see cref="EmailView"/> (#42): icon, name and size, with a link to download it.</summary>
/// <remarks>
/// <para>Render modes: markup only; the same in all modes.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the link (or to the box without <see cref="Href"/>).</para>
/// </remarks>
public partial class EmailAttachment
{
    /// <summary>Name of the file.</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>Size in bytes ("2.4 MB", with the culture).</summary>
    [Parameter] public long? Size { get; set; }

    /// <summary>
    /// Address of the file. Without it, the attachment is not a link. Validate it if it comes from the message itself (no
    /// <c>javascript:</c>).
    /// </summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Whether the link downloads the file with its <see cref="Name"/> (<c>download</c>) instead of opening it (default <see langword="true"/>).</summary>
    [Parameter] public bool Download { get; set; } = true;

    /// <summary>Icon of the file (a paper clip by default).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }
}

using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Avatar (<c>&lt;div class="avatar avatar-m"&gt;</c>): an image (<see cref="Src"/>), the initials
/// of a name (<see cref="Name"/>), a short text (<see cref="Text"/>, e.g. "+3"), an emoji
/// (<see cref="Emoji"/>) or free content such as an icon (<see cref="ChildContent"/>), in that order of priority.
/// Supports a presence status (<see cref="Status"/>), sizes from 24 to 150 px, shape and border.
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR: it has no behavior.</para>
/// <para>Inside an <see cref="AvatarGroup"/>, if <see cref="Size"/> is not set it uses the group's size.</para>
/// <para>Accessibility: the image uses <see cref="Alt"/> (or <see cref="Name"/>) as alternative text; the initials are
/// exposed as <c>role="img"</c> with the full name; the status is announced with hidden text
/// (<see cref="StatusLabel"/>), because the colored dot is only visual.</para>
/// <para>The <c>avatar*</c> classes are Ph4Blazor extensions: with the Bootstrap theme, <c>ph4blazor-compat.css</c>
/// provides them.</para>
/// </remarks>
public partial class Avatar
{
    /// <summary>Image URL.</summary>
    [Parameter] public string? Src { get; set; }

    /// <summary>
    /// Alternative text of the image, or accessible name of the initials, the text or the emoji. Default:
    /// <see cref="Name"/> (or a decorative image if there is no name either).
    /// </summary>
    [Parameter] public string? Alt { get; set; }

    /// <summary>Person's name: without <see cref="Src"/>, their initials are shown.</summary>
    [Parameter] public string? Name { get; set; }

    /// <summary>Initials to show instead of those calculated from <see cref="Name"/>.</summary>
    [Parameter] public string? Initials { get; set; }

    /// <summary>Short text instead of an image or initials (for example, the "+3" counter of a group).</summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>Emoji instead of an image or initials.</summary>
    [Parameter] public string? Emoji { get; set; }

    /// <summary>Free content (an icon, for example) if there is no image, name, text or emoji.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Size; <see langword="null"/> for that of the <see cref="AvatarGroup"/> or <see cref="AvatarSize.Medium"/>.</summary>
    [Parameter] public AvatarSize? Size { get; set; }

    /// <summary>Shape (default: round).</summary>
    [Parameter] public AvatarShape Shape { get; set; } = AvatarShape.Circle;

    /// <summary>Presence status: a colored dot in the corner.</summary>
    [Parameter] public AvatarStatus Status { get; set; }

    /// <summary>
    /// Hidden text that announces <see cref="Status"/> to screen readers (default: the localized texts
    /// <see cref="Ph4TextKeys.AvatarOnline"/>…: "Online", "Offline", "Away" or "Do not disturb"); empty string to not announce it.
    /// </summary>
    [Parameter] public string? StatusLabel { get; set; }

    /// <summary>With a border around the image or initials (<c>avatar-bordered</c>).</summary>
    [Parameter] public bool Bordered { get; set; }

    [CascadingParameter] private AvatarGroup? Group { get; set; }

    private AvatarSize TamanoEfectivo => Size ?? Group?.Size ?? AvatarSize.Medium;

    private string? TextoEstado => StatusLabel ?? Status switch
    {
        AvatarStatus.Online => GetText(Ph4TextKeys.AvatarOnline),
        AvatarStatus.Offline => GetText(Ph4TextKeys.AvatarOffline),
        AvatarStatus.Away => GetText(Ph4TextKeys.AvatarAway),
        AvatarStatus.DoNotDisturb => GetText(Ph4TextKeys.AvatarDoNotDisturb),
        _ => null,
    };

    /// <summary>
    /// Initials of a name: the first letter (or digit) of the first and last word, in uppercase.
    /// "Asif" gives "A"; "Ana María López" gives "AL".
    /// </summary>
    internal static string GetInitials(string name)
    {
        var palabras = name.Split([' ', '\t', '\n', '\r', '-', '_', '.'], StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.FirstOrDefault(char.IsLetterOrDigit))
            .Where(c => c != default)
            .ToList();
        return palabras.Count switch
        {
            0 => string.Empty,
            1 => char.ToUpperInvariant(palabras[0]).ToString(),
            _ => string.Concat(char.ToUpperInvariant(palabras[0]), char.ToUpperInvariant(palabras[^1])),
        };
    }
}

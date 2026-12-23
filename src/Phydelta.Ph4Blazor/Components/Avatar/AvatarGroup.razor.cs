using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Group of overlapping avatars (<c>&lt;div class="avatar-group" role="group"&gt;</c>), with an optional final
/// "+N" avatar (<see cref="MoreCount"/>) for those not shown.
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR.</para>
/// <para>Give it an accessible name with <c>aria-label</c> (it goes on the root element). The <see cref="Avatar"/>s without an
/// <see cref="Avatar.Size"/> use <see cref="Size"/>; the group is passed down as a fixed cascading value, so changing
/// <see cref="Size"/> on the fly only affects avatars that are rendered again.</para>
/// </remarks>
public partial class AvatarGroup
{
    /// <summary>The <see cref="Avatar"/> items of the group.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Denser spacing (<c>avatar-group-dense</c>).</summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>Size of the avatars that do not set their own, and of the "+N" counter.</summary>
    [Parameter] public AvatarSize Size { get; set; } = AvatarSize.Medium;

    /// <summary>Number of avatars not shown: if greater than 0, a "+N" avatar is added at the end.</summary>
    [Parameter] public int MoreCount { get; set; }

    /// <summary>Shape of the "+N" avatar (default: round).</summary>
    [Parameter] public AvatarShape MoreShape { get; set; } = AvatarShape.Circle;

    /// <summary>
    /// Accessible name of the "+N" avatar, based on <see cref="MoreCount"/> (default: the localized text
    /// <see cref="Ph4TextKeys.AvatarGroupMore"/>: "N more"); <see langword="null"/> so that the "+N" text is read.
    /// </summary>
    [Parameter] public Func<int, string>? MoreLabel { get; set; }

    /// <summary>Creates the group with the localized accessible name of the "+N" avatar.</summary>
    public AvatarGroup() => MoreLabel = n => FormatText(Ph4TextKeys.AvatarGroupMore, n);
}

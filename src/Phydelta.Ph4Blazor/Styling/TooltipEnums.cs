namespace Phydelta.Ph4Blazor;

// Enums of Tooltip and Popover (M2, issue #16). The side uses the common Placement enum.

/// <summary>
/// What opens and closes a <see cref="Tooltip"/> or a <see cref="Popover"/> (Bootstrap's <c>trigger</c> option). They
/// are combined with <c>|</c>: <c>TooltipTrigger.Hover | TooltipTrigger.Focus</c>.
/// </summary>
[Flags]
public enum TooltipTrigger
{
    /// <summary>Nothing: only from code (<c>@bind-Open</c>, <c>ShowAsync</c>…) (<c>trigger: 'manual'</c>).</summary>
    Manual = 0,

    /// <summary>On pointer hover; closes when it leaves (<c>'hover'</c>).</summary>
    Hover = 1,

    /// <summary>On receiving focus; closes when it loses it (<c>'focus'</c>).</summary>
    Focus = 2,

    /// <summary>On click, which opens and closes (<c>'click'</c>). In a <see cref="Popover"/> a click outside also closes it.</summary>
    Click = 4,
}

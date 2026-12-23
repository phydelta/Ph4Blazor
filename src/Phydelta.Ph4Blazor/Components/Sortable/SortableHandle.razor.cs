using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Drag handle of an item of a <see cref="SortableList{TItem}"/> with
/// <see cref="SortableList{TItem}.Handle"/>: the item is only dragged from here, and the handle receives keyboard focus.
/// It goes inside <see cref="SortableList{TItem}.ItemTemplate"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;SortableList TItem="string" Items="steps" Handle="true" OnUpdate="e =&gt; e.ApplyTo(steps)"&gt;
///   &lt;ItemTemplate&gt;&lt;div class="d-flex gap-2"&gt;&lt;SortableHandle /&gt; @context&lt;/div&gt;&lt;/ItemTemplate&gt;
/// &lt;/SortableList&gt;
/// </code>
/// </example>
/// <remarks>
/// With interactivity, in a list with handles and on an item that can be grabbed, it is a <c>&lt;button type="button"&gt;</c>
/// with an accessible name (<see cref="AriaLabel"/>), <c>aria-roledescription</c> and the keyboard instructions. Otherwise (Static
/// SSR, list or item disabled, or a list without <see cref="SortableList{TItem}.Handle"/>) it is a decorative icon
/// (<c>aria-hidden</c>), with no focus or events.
/// </remarks>
public partial class SortableHandle : Ph4ComponentBase
{
    [CascadingParameter] private SortableItemContext? Context { get; set; }

    /// <summary>Content of the handle; without a value, a six-dot icon.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the handle (<c>aria-label</c>). Without a value, the localized text (<see cref="Ph4TextKeys.SortableHandleLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

}

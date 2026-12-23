using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Input group (<c>input-group</c>): a control with text, icons (<see cref="InputGroupText"/>), buttons
/// (<see cref="Button"/>), or checkboxes attached to one or both sides.
/// </summary>
/// <example>
/// <code>
/// &lt;InputGroup&gt;
///   &lt;InputGroupText&gt;@@&lt;/InputGroupText&gt;
///   &lt;FormInput @bind-Value="model.User" placeholder="User" aria-label="User" /&gt;
///   &lt;Button Color="Color.Primary" Type="ButtonType.Submit"&gt;Search&lt;/Button&gt;
/// &lt;/InputGroup&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The size (<see cref="Size"/>, or that of the containing <see cref="FormField"/>) applies to the whole group
/// (<c>input-group-sm</c>/<c>-lg</c>): the theme controls inside do not add their own.</para>
/// <para>Inside a <see cref="FormField"/>, the validation message goes below the group. To render it inside (with
/// Bootstrap's corners), set <see cref="HasValidation"/> and put a <see cref="FormValidationMessage{TValue}"/> as the
/// last child.</para>
/// <para>Markup only: the same in all render modes.</para>
/// </remarks>
public partial class InputGroup
{
    /// <summary>Controls, texts, and buttons of the group, in order.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Size of the group. Without it, that of the containing <see cref="FormField"/> (or the normal one).</summary>
    [Parameter] public Size? Size { get; set; }

    /// <summary>
    /// Whether the group can wrap onto several lines on narrow screens. Default <see langword="true"/>;
    /// <see langword="false"/> adds <c>flex-nowrap</c>.
    /// </summary>
    [Parameter] public bool Wrap { get; set; } = true;

    /// <summary>Whether the validation message is inside the group (<c>has-validation</c>).</summary>
    [Parameter] public bool HasValidation { get; set; }

    [CascadingParameter] private FormFieldContext? FormField { get; set; }

    private Size CurrentSize => Size ?? FormField?.Size ?? Phydelta.Ph4Blazor.Size.Medium;
}

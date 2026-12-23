using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Limits the <see cref="Hotkey"/> items in its content to when the focus is inside it (an editor, a panel). A shortcut with
/// a scope takes precedence over a global one with the same combination, and between nested scopes the innermost one wins.
/// </summary>
/// <example>
/// <code>
/// &lt;HotkeyScope Class="border rounded p-3"&gt;
///   &lt;Hotkey Keys="Mod+Enter" Description="Send" AllowInInputs="true" OnPressed="SendAsync" /&gt;
///   &lt;textarea class="form-control"&gt;&lt;/textarea&gt;
/// &lt;/HotkeyScope&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Renders a <c>div</c> (<see cref="IStyleProvider.HotkeyScope"/>) with its content;
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to that element. It is not focusable by itself: the focus is
/// held by its controls (or it adds <c>tabindex="-1"</c> or <c>"0"</c> if the content has none).</para>
/// <para>Render modes: the container renders the same in all of them; the shortcuts require interactivity (see
/// <see cref="Hotkey"/>).</para>
/// </remarks>
public partial class HotkeyScope
{
    /// <summary>Content (with its <see cref="Hotkey"/> items).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>The element that limits the shortcuts.</summary>
    public ElementReference Element { get; private set; }
}

using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>Options of a keyboard shortcut registered with <see cref="HotkeyService"/>.</summary>
public sealed class HotkeyOptions
{
    /// <summary>What the shortcut does; the help (<see cref="HotkeysHelp"/>) displays it.</summary>
    public string? Description { get; init; }

    /// <summary>Group in which it appears in the help (<c>"Editing"</c>, <c>"Navigation"</c>…); without a value, the general group.</summary>
    public string? Group { get; init; }

    /// <summary>
    /// Whether the browser's action is canceled (<c>preventDefault</c>), for example saving the page with <c>Ctrl+S</c>.
    /// By default, <see langword="true"/>.
    /// </summary>
    public bool PreventDefault { get; init; } = true;

    /// <summary>
    /// Whether it also fires with focus in a text field (<c>input</c>, <c>textarea</c>, <c>select</c> or
    /// <c>contenteditable</c>). By default, no: <c>?</c> or <c>/</c> are typed normally.
    /// </summary>
    public bool AllowInInputs { get; init; }

    /// <summary>
    /// Element that limits the shortcut to its content: it only fires with focus inside it, and takes precedence over a
    /// global shortcut with the same combination. Without a value, the shortcut is global.
    /// </summary>
    public ElementReference? Scope { get; init; }

    /// <summary>Whether it appears in the help (<see cref="HotkeysHelp"/>). By default, yes.</summary>
    public bool ShowInHelp { get; init; } = true;
}

using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Emoji picker (#42, replaces <c>picmo</c>): a button that opens a panel with the emojis by categories; choosing one
/// raises <see cref="OnSelect"/>, closes the panel and returns the focus to the button.
/// </summary>
/// <remarks>
/// <para>No JS of its own and no dependencies: it is a <see cref="Dropdown"/> (positioning, Escape and click outside)
/// with a grid of buttons. Each emoji is announced by the screen reader with its own name. The categories and the
/// emojis are those of <see cref="EmojiCatalog.Default"/>, or those of <see cref="Categories"/>.</para>
/// <para>Render modes: requires interactivity. In Static SSR the button is rendered disabled.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <see cref="Dropdown"/>.</para>
/// </remarks>
public partial class EmojiPicker
{
    private readonly string _idBase = ElementIds.Next("emoji");
    private bool _open;
    private Dropdown? _dropdown;

    /// <summary>Raised with the chosen emoji.</summary>
    [Parameter] public EventCallback<string> OnSelect { get; set; }

    /// <summary>Accessible name of the button and the panel. Without it, the localized one (<see cref="Ph4TextKeys.EmojiPickerLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Icon of the button (Feather <c>smile</c> by default).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Categories and emojis offered. Without them, <see cref="EmojiCatalog.Default"/>.</summary>
    [Parameter] public IReadOnlyList<EmojiCategory>? Categories { get; set; }

    /// <summary>Side on which the panel opens (default, above: the picker usually goes at the bottom of a chat).</summary>
    [Parameter] public Placement Placement { get; set; } = Placement.Top;

    /// <summary>Whether the button is disabled.</summary>
    [Parameter] public bool Disabled { get; set; }

    private string TitleOf(string clave) => clave switch
    {
        EmojiCatalog.Smileys => GetText(Ph4TextKeys.EmojiPickerSmileys),
        EmojiCatalog.Gestures => GetText(Ph4TextKeys.EmojiPickerGestures),
        EmojiCatalog.Animals => GetText(Ph4TextKeys.EmojiPickerAnimals),
        EmojiCatalog.Food => GetText(Ph4TextKeys.EmojiPickerFood),
        EmojiCatalog.Activities => GetText(Ph4TextKeys.EmojiPickerActivities),
        EmojiCatalog.Travel => GetText(Ph4TextKeys.EmojiPickerTravel),
        EmojiCatalog.Objects => GetText(Ph4TextKeys.EmojiPickerObjects),
        EmojiCatalog.Symbols => GetText(Ph4TextKeys.EmojiPickerSymbols),
        _ => clave,
    };

    private void OnOpenChanged(bool open) => _open = open;

    private async Task SelectAsync(string emoji)
    {
        if (_dropdown is not null)
        {
            await _dropdown.CloseAndFocusToggleAsync();
        }

        _open = false;
        await OnSelect.InvokeAsync(emoji);
    }
}

using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Box to write a message of a <see cref="Chat"/> (#42): extra actions, an <see cref="EmojiPicker"/>, the text field
/// and the send button. Intro or the button raise <see cref="OnSend"/> with the text and empty the field.
/// </summary>
/// <remarks>
/// <para>The text can be bound with <c>@bind-Value</c> (for drafts); without it, the component keeps it.</para>
/// <para>Render modes: requires interactivity. In Static SSR the field and the buttons are rendered disabled (a form
/// that sends nothing would be a control that seems usable and does nothing).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the <c>&lt;form&gt;</c>.</para>
/// </remarks>
public partial class ChatComposer
{
    private string _text = string.Empty;

    /// <summary>Text being written.</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Raised when the text changes (<c>@bind-Value</c>).</summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>Raised with the text (without the spaces at the ends) when the message is sent; then the field is emptied.</summary>
    [Parameter] public EventCallback<string> OnSend { get; set; }

    /// <summary>Text shown in the empty field. Without it, the localized one (<see cref="Ph4TextKeys.ChatComposerPlaceholder"/>).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Accessible name of the field. Without it, the localized one (<see cref="Ph4TextKeys.ChatComposerLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Accessible name of the send button. Without it, the localized one (<see cref="Ph4TextKeys.ChatSend"/>).</summary>
    [Parameter] public string? SendLabel { get; set; }

    /// <summary>Accessible name of the emoji button (<see cref="EmojiPicker.AriaLabel"/>).</summary>
    [Parameter] public string? EmojiLabel { get; set; }

    /// <summary>Icon of the send button (Feather <c>send</c> by default).</summary>
    [Parameter] public RenderFragment? SendIcon { get; set; }

    /// <summary>Buttons before the field (attach a file, record audio…).</summary>
    [Parameter] public RenderFragment? ActionsContent { get; set; }

    /// <summary>Whether the <see cref="EmojiPicker"/> is shown (default <see langword="true"/>).</summary>
    [Parameter] public bool ShowEmojiPicker { get; set; } = true;

    /// <summary>Maximum length of the text (0, no limit).</summary>
    [Parameter] public int MaxLength { get; set; }

    /// <summary>Whether the box is disabled.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (ValueChanged.HasDelegate || Value is not null)
        {
            _text = Value ?? string.Empty;
        }
    }

    private Task OnInputAsync(ChangeEventArgs e) => SetTextAsync(e.Value?.ToString() ?? string.Empty);

    // An emoji that does not fit entirely in MaxLength is not inserted (it is not split in half).
    private Task InsertEmojiAsync(string emoji) =>
        MaxLength > 0 && _text.Length + emoji.Length > MaxLength ? Task.CompletedTask : SetTextAsync(_text + emoji);

    private async Task SetTextAsync(string texto)
    {
        if (MaxLength > 0 && texto.Length > MaxLength)
        {
            // Trims without leaving half a surrogate pair (an emoji) at the end.
            var corte = char.IsHighSurrogate(texto[MaxLength - 1]) ? MaxLength - 1 : MaxLength;
            texto = texto[..corte];
        }

        _text = texto;
        await ValueChanged.InvokeAsync(texto);
    }

    private async Task SendAsync()
    {
        var texto = _text.Trim();
        if (Disabled || texto.Length == 0)
        {
            return;
        }

        await SetTextAsync(string.Empty);
        await OnSend.InvokeAsync(texto);
    }
}

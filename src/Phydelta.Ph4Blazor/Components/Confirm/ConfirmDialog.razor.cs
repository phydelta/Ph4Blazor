using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Content of the confirmation dialog that <see cref="ConfirmService"/> opens: header with title and close button,
/// message (text or <see cref="RenderFragment"/>), optional typed-confirmation field, and the cancel and confirm buttons.
/// Not used directly: open it with <see cref="ConfirmService.ConfirmAsync(ConfirmOptions, CancellationToken)"/>.
/// </summary>
/// <remarks>
/// <para>It is shown inside a <see cref="Modal"/> of the <see cref="ModalHost"/> and receives its
/// <see cref="ModalReference"/> in cascade: confirming closes it with <c>ModalResult.Ok(true)</c> and canceling, with
/// <see cref="ModalResult.Cancel"/>. With <see cref="ConfirmOptions.RequireTypedText"/>, the confirm button is
/// disabled until the typed text matches (according to <see cref="ConfirmOptions.TypedTextComparison"/>) and Enter in the
/// field confirms.</para>
/// <para>Accessibility: the title gives the modal its name (<c>aria-labelledby</c>) and the message describes it
/// (<c>aria-describedby</c>, set by <see cref="ConfirmService"/>); the field has its <c>&lt;label&gt;</c>. The initial focus
/// (<c>autofocus</c>) goes to the field or, if there is none, to the cancel button.</para>
/// <para><see cref="Ph4ComponentBase.Id"/> is the base of the internal ids (<c>{Id}-message</c>, <c>{Id}-input</c>,
/// <c>{Id}-cancel</c>, <c>{Id}-confirm</c>); <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <see cref="ModalBody"/>. The classes and style of the <c>modal</c> element are passed with
/// <see cref="ConfirmOptions.Class"/> and <see cref="ConfirmOptions.Style"/>.</para>
/// <para>Render modes: it is only painted with interactivity (through <see cref="ModalHost"/>).</para>
/// </remarks>
public partial class ConfirmDialog
{
    private readonly string _defaultId = string.Create(CultureInfo.InvariantCulture, $"p4b-confirm-{Guid.NewGuid():N}")[..20];
    private string? _typed;

    /// <summary>Dialog options (those of <see cref="ConfirmService.ConfirmAsync(ConfirmOptions, CancellationToken)"/>).</summary>
    [Parameter, EditorRequired] public ConfirmOptions Options { get; set; } = default!;

    /// <summary>The modal in which it is shown (set by the <see cref="ModalHost"/>).</summary>
    [CascadingParameter] public ModalReference? Modal { get; set; }

    /// <summary>Whether the typed text matches <see cref="ConfirmOptions.RequireTypedText"/> (or no typed confirmation is required).</summary>
    public bool CanConfirm =>
        !Options.RequiresTypedText || string.Equals(_typed ?? "", Options.RequireTypedText, Options.TypedTextComparison);

    internal static string MessageId(string baseId) => $"{baseId}-message";

    private string BaseId => Id ?? _defaultId;

    private string InputId => $"{BaseId}-input";

    private bool HasMessage => Options.MessageContent is not null || !string.IsNullOrEmpty(Options.Message);

    /// <inheritdoc />
    protected override void OnParametersSet() => ArgumentNullException.ThrowIfNull(Options);

    // "Type {0} to confirm.": the text to type is shown in bold in place of {0}.
    private RenderFragment LabelContent => builder =>
    {
        var formato = Options.TypedTextLabel ?? Text(Ph4TextKeys.ConfirmTypedTextLabel);
        var partes = formato.Split("{0}", 2);
        builder.AddContent(0, partes[0]);
        if (partes.Length == 2)
        {
            builder.OpenElement(1, "strong");
            builder.AddContent(2, Options.RequireTypedText);
            builder.CloseElement();
            builder.AddContent(3, partes[1]);
        }
    };

    // The dialog texts, in the culture of the options if there is one (the Ph4Culture inside does not reach here).
    private string Text(string key) => Options.Culture is { } cultura ? Texts.Get(key, cultura) : GetText(key);

    private void Confirm()
    {
        if (CanConfirm)
        {
            Modal?.Close(ModalResult.Ok(true));
        }
    }

    private void Cancel() => Modal?.Cancel();
}

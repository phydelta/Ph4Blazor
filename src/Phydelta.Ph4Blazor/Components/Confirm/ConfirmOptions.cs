using System.Globalization;
using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Options of a confirmation dialog opened with <see cref="ConfirmService.ConfirmAsync(ConfirmOptions, CancellationToken)"/>.
/// Texts without a value (<see langword="null"/>) are the library's localized ones (ADR-007).
/// </summary>
/// <example>
/// <code>
/// // Deletion with typed confirmation, as GitHub does when deleting a repository.
/// var delete = await Confirm.ConfirmAsync(new ConfirmOptions
/// {
///     Title = "Delete the page",
///     Message = $"'{page.Title}' and its history will be deleted. This cannot be undone.",
///     ConfirmText = "Delete the page",
///     Color = Color.Danger,
///     RequireTypedText = page.Slug,
/// });
/// </code>
/// </example>
public sealed class ConfirmOptions
{
    /// <summary>Title of the dialog. Without a value, the localized text (<see cref="Ph4TextKeys.ConfirmTitle"/>).</summary>
    public string? Title { get; init; }

    /// <summary>Message as plain text. If there is <see cref="MessageContent"/>, this one is used instead.</summary>
    public string? Message { get; init; }

    /// <summary>Message with markup (bold, lists, links). Takes precedence over <see cref="Message"/>.</summary>
    public RenderFragment? MessageContent { get; init; }

    /// <summary>Text of the confirm button. Without a value, the localized text (<see cref="Ph4TextKeys.ConfirmAccept"/>).</summary>
    public string? ConfirmText { get; init; }

    /// <summary>Text of the cancel button. Without a value, the localized text (<see cref="Ph4TextKeys.ConfirmCancel"/>).</summary>
    public string? CancelText { get; init; }

    /// <summary>
    /// Variant of the dialog: the color of the confirm button (<see cref="Color.Primary"/> by default). Use
    /// <see cref="Color.Danger"/> for destructive actions.
    /// </summary>
    public Color Color { get; init; } = Color.Primary;

    /// <summary>
    /// Text the user has to type (a name, a slug, a path) to enable the confirm button. Without a value
    /// (or empty), it is not required. It is shown in bold in the field label (<see cref="TypedTextLabel"/>).
    /// </summary>
    public string? RequireTypedText { get; init; }

    /// <summary>
    /// How the typed text is compared with <see cref="RequireTypedText"/>: exact (<see cref="StringComparison.Ordinal"/>,
    /// default) or case-insensitive (<see cref="StringComparison.OrdinalIgnoreCase"/>,
    /// <see cref="StringComparison.CurrentCultureIgnoreCase"/>…). Spaces are not trimmed.
    /// </summary>
    public StringComparison TypedTextComparison { get; init; } = StringComparison.Ordinal;

    /// <summary>
    /// Label of the typed-confirmation field; <c>{0}</c> is replaced by <see cref="RequireTypedText"/> in bold.
    /// Without a value, the localized text (<see cref="Ph4TextKeys.ConfirmTypedTextLabel"/>: "Type {0} to confirm." (es: "Escribe {0} para confirmar.")).
    /// </summary>
    public string? TypedTextLabel { get; init; }

    /// <summary>Example text of the typed-confirmation field (<c>placeholder</c>). Without a value, none.</summary>
    public string? TypedTextPlaceholder { get; init; }

    /// <summary>Accessible name of the close (X) button. Without a value, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    public string? CloseLabel { get; init; }

    /// <summary>
    /// Culture of the dialog's localized texts. Without a value, the application's current one. The dialog is painted in the
    /// <see cref="ModalHost"/> of the layout, outside any <see cref="Ph4Culture"/> of the page: use it to open it in the
    /// language of that part of the page.
    /// </summary>
    public CultureInfo? Culture { get; init; }

    /// <inheritdoc cref="Modal.Size"/>
    public ModalSize Size { get; init; }

    /// <summary>Vertically centered (<c>modal-dialog-centered</c>); by default, yes.</summary>
    public bool Centered { get; init; } = true;

    /// <summary>
    /// Backdrop: with close on click (default: counts as cancel), static, or none. Escape always cancels.
    /// </summary>
    public OverlayBackdrop Backdrop { get; init; }

    /// <summary>Additional classes of the <c>modal</c> element, added to the generated ones.</summary>
    public string? Class { get; init; }

    /// <summary>Additional style of the <c>modal</c> element (combined with the generated one and taking precedence).</summary>
    public string? Style { get; init; }

    /// <summary>Additional attributes of the <c>modal</c> element (<c>data-*</c>, <c>aria-*</c>…).</summary>
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; init; }

    internal bool RequiresTypedText => !string.IsNullOrEmpty(RequireTypedText);
}

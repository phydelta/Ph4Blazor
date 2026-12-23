
namespace Phydelta.Ph4Blazor;

/// <summary>
/// Options of a modal opened with <see cref="ModalService"/>: the same as the parameters of <see cref="Modal"/> and
/// an optional title.
/// </summary>
public sealed class ModalOptions
{
    /// <summary>
    /// Title: if given, the <see cref="ModalHost"/> puts a <see cref="ModalHeader"/> with a
    /// <see cref="ModalTitle"/> and the close X before the component. Otherwise, the component paints its own header.
    /// </summary>
    public string? Title { get; init; }

    /// <inheritdoc cref="Modal.Size"/>
    public ModalSize Size { get; init; }

    /// <inheritdoc cref="Modal.Centered"/>
    public bool Centered { get; init; }

    /// <inheritdoc cref="Modal.Scrollable"/>
    public bool Scrollable { get; init; }

    /// <inheritdoc cref="Modal.Fullscreen"/>
    public ModalFullscreen Fullscreen { get; init; }

    /// <inheritdoc cref="Modal.Backdrop"/>
    public OverlayBackdrop Backdrop { get; init; }

    /// <inheritdoc cref="Modal.Keyboard"/>
    public bool Keyboard { get; init; } = true;

    /// <inheritdoc cref="Modal.Animated"/>
    public bool Animated { get; init; } = true;

    /// <summary>Additional classes of the <c>modal</c> element.</summary>
    public string? Class { get; init; }

    /// <summary>Additional style of the <c>modal</c> element (combined with the component's and takes precedence).</summary>
    public string? Style { get; init; }

    /// <summary>
    /// Additional attributes of the <c>modal</c> element (<c>aria-*</c>, <c>data-*</c>…), like
    /// <see cref="Ph4ComponentBase.AdditionalAttributes"/>.
    /// </summary>
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; init; }

    /// <inheritdoc cref="Modal.DialogClass"/>
    public string? DialogClass { get; init; }

    /// <inheritdoc cref="Modal.ContentClass"/>
    public string? ContentClass { get; init; }
}

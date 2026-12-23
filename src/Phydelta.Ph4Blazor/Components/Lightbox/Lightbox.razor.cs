using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Image (and video) gallery that enlarges in a full-screen <see cref="Modal"/> (replaces glightbox and bigpicture).
/// Each <see cref="LightboxItem"/> is a thumbnail that opens the gallery at its image. Inside, the user moves from one
/// to another with a <see cref="Carousel"/> (controls, keyboard arrows and touch gestures), with a counter "N / M",
/// and it closes with the close button, Escape or the background.
/// </summary>
/// <example>
/// <code>
/// &lt;Lightbox Title="Trip" Class="row g-3"&gt;
///   &lt;LightboxItem Class="col-4" Src="large-1.jpg" Thumbnail="thumb-1.jpg" Alt="Beach" Caption="The beach" /&gt;
///   &lt;LightboxItem Class="col-4" Src="video.mp4" Type="LightboxMediaType.Video" Thumbnail="poster.jpg" Alt="Walk" /&gt;
/// &lt;/Lightbox&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The component is a <c>&lt;div&gt;</c> (for the thumbnail grid: <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/>) with the thumbnails, and the modal. Several galleries on a page
/// are several <see cref="Lightbox"/> components (like the <c>data-gallery</c> groups of glightbox).</para>
/// <para>Accessibility: that of the <see cref="Modal"/> (<c>role="dialog"</c>, <em>focus trap</em>, focus returned to the
/// thumbnail when closed) and that of the <see cref="Carousel"/> (each image is "N of M"); the dialog's title is
/// <see cref="Title"/> (hidden) plus the counter. The thumbnails are links with <c>aria-haspopup="dialog"</c>; each
/// image needs its <see cref="LightboxItem.Alt"/>.</para>
/// <para>Render modes (<c>docs/render-modes.md</c>): opening the gallery requires interactivity. In <b>Static
/// SSR</b> there is no modal: each thumbnail is a normal link to its image or video, which the browser opens. In the
/// <b>prerender</b> the thumbnail markup is the interactive one (a click before interactivity follows the
/// link); the modal and its JavaScript only exist while it is open.</para>
/// </remarks>
public partial class Lightbox
{
    private readonly List<LightboxItem> _items = [];
    private readonly string _modalId = ElementIds.Next("lightbox");
    private bool _open;
    private int _index;

    /// <summary>Thumbnails (<see cref="LightboxItem"/>) and the rest of the gallery content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the gallery (hidden title of the dialog and name of the carousel). If not set, the localized text (<see cref="Ph4TextKeys.LightboxTitle"/>).</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Format of the dialog counter, with <c>{0}</c> the image number and <c>{1}</c> the total; default "{0} / {1}".</summary>
    [Parameter] public string CounterFormat { get; set; } = "{0} / {1}";

    /// <summary>Format of the name of each image inside the carousel. If not set, the localized text (<see cref="Ph4TextKeys.SlideLabel"/>).</summary>
    [Parameter] public string? SlideLabelFormat { get; set; }

    /// <summary>Accessible name of the close button. If not set, the localized text (<see cref="Ph4TextKeys.Close"/>).</summary>
    [Parameter] public string? CloseLabel { get; set; }

    /// <summary>Hidden text of the previous control. If not set, the localized text (<see cref="Ph4TextKeys.Previous"/>).</summary>
    [Parameter] public string? PreviousLabel { get; set; }

    /// <summary>Hidden text of the next control. If not set, the localized text (<see cref="Ph4TextKeys.Next"/>).</summary>
    [Parameter] public string? NextLabel { get; set; }

    private string TitleOrDefault => Title ?? GetText(Ph4TextKeys.LightboxTitle);

    /// <summary>Wraps around when reaching the first or the last image (default).</summary>
    [Parameter] public bool Wrap { get; set; } = true;

    /// <summary>Animations of the modal and between images (default).</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Whether the gallery is visible.</summary>
    public bool IsVisible => _open;

    /// <summary>Index (from 0) of the image that is being viewed, or was last viewed.</summary>
    public int ActiveIndex => _index;

    /// <summary>Number of images.</summary>
    public int Count => _items.Count;

    /// <summary>Id of the modal (for tests and styles).</summary>
    public string ModalId => Id is null ? _modalId : $"{Id}-modal";

    private string Counter => _items.Count == 0
        ? string.Empty
        : string.Format(Culture, CounterFormat, _index + 1, _items.Count);

    /// <summary>Shows the gallery at image <paramref name="index"/> (from 0). Without interactivity it does nothing.</summary>
    public Task ShowAsync(int index = 0)
    {
        if (IsStaticRendering || _items.Count == 0)
        {
            return Task.CompletedTask;
        }

        _index = Math.Clamp(index, 0, _items.Count - 1);
        _open = true;
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Hides the gallery.</summary>
    public Task HideAsync()
    {
        _open = false;
        StateHasChanged();
        return Task.CompletedTask;
    }

    internal Task ShowAsync(LightboxItem item)
    {
        var indice = _items.IndexOf(item);
        return indice < 0 ? Task.CompletedTask : ShowAsync(indice);
    }

    internal bool IsStatic => IsStaticRendering;

    internal void Register(LightboxItem item)
    {
        _items.Add(item);
        StateHasChanged();
    }

    internal void Unregister(LightboxItem item)
    {
        var indice = _items.IndexOf(item);
        if (indice < 0)
        {
            return;
        }

        _items.RemoveAt(indice);
        if (_items.Count == 0)
        {
            _open = false;
        }
        else if (indice < _index || _index >= _items.Count)
        {
            _index = Math.Max(0, _index - 1);
        }
        StateHasChanged();
    }

    private void OnVisibleChanged(bool visible) => _open = visible;

    private void OnIndexChanged(int index) => _index = index;
}

using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Image or video of a <see cref="Lightbox"/> and its trigger: a link (<c>&lt;a href="Src"&gt;</c>) with the thumbnail
/// (<see cref="Thumbnail"/>, or the image itself) or with the content specified, which opens the gallery at this item.
/// </summary>
/// <remarks>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the link (for example, the grid column).</para>
/// <para>Render modes: in Static SSR the link goes to <see cref="Src"/> (the browser opens the image or video);
/// with interactivity it opens the gallery (see <see cref="Lightbox"/>).</para>
/// </remarks>
public partial class LightboxItem
{
    [CascadingParameter] private Lightbox? Parent { get; set; }

    /// <summary>URL of the enlarged image (or video); also the link target without interactivity.</summary>
    [Parameter, EditorRequired] public string Src { get; set; } = default!;

    /// <summary>URL of the thumbnail (and of the video poster); default: the image itself.</summary>
    [Parameter] public string? Thumbnail { get; set; }

    /// <summary>Alternative text of the image (and of the thumbnail); accessible name of the video.</summary>
    [Parameter] public string? Alt { get; set; }

    /// <summary>Caption of the enlarged image.</summary>
    [Parameter] public string? Caption { get; set; }

    /// <summary>Image (default) or video.</summary>
    [Parameter] public LightboxMediaType Type { get; set; }

    /// <summary>Trigger content instead of the thumbnail (an image with other classes, a text…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private string? ThumbnailSource => Thumbnail ?? (Type == LightboxMediaType.Image ? Src : null);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(LightboxItem)} must be inside a {nameof(Lightbox)}.");
        }

        Parent.Register(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (string.IsNullOrEmpty(Src))
        {
            throw new InvalidOperationException($"{nameof(LightboxItem)}.{nameof(Src)} is required.");
        }
    }

    private Task OpenAsync() => Parent!.ShowAsync(this);

    /// <inheritdoc />
    public void Dispose() => Parent?.Unregister(this);
}

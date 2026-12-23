using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Default icons of <see cref="Rating{TValue}"/> and <see cref="FileDropZone"/> (#23): inline Feather SVGs (MIT), like
/// those of <see cref="AuthIcons"/>, so as not to depend on <c>Phydelta.Ph4Blazor.Icons</c>. All are decorative
/// (<c>aria-hidden</c>) and measure <c>1em</c> unless stated otherwise, so they take the font's size.
/// </summary>
internal static class FormIcons
{
    private const string StarPoints =
        "<polygon points=\"12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2\"></polygon>";

        /// <summary>Filled star (the rating's).</summary>
    public static readonly RenderFragment StarFilled = Svg(StarPoints, "1em", fill: true);

        /// <summary>Empty star (the rating's background).</summary>
    public static readonly RenderFragment StarEmpty = Svg(StarPoints, "1em");

        /// <summary>Cloud with an arrow (message of the drop zone).</summary>
    public static readonly RenderFragment UploadCloud = Svg(
        "<polyline points=\"16 16 12 12 8 16\"></polyline><line x1=\"12\" y1=\"12\" x2=\"12\" y2=\"21\"></line>"
        + "<path d=\"M20.39 18.39A5 5 0 0 0 18 9h-1.26A8 8 0 1 0 3 16.3\"></path><polyline points=\"16 16 12 12 8 16\"></polyline>", "25");

        /// <summary>File (thumbnail of what is not an image).</summary>
    public static readonly RenderFragment File = Svg(
        "<path d=\"M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z\"></path><polyline points=\"13 2 13 9 20 9\"></polyline>", "1em");

        /// <summary>Cross (remove or cancel).</summary>
    public static readonly RenderFragment Close = Svg(
        "<line x1=\"18\" y1=\"6\" x2=\"6\" y2=\"18\"></line><line x1=\"6\" y1=\"6\" x2=\"18\" y2=\"18\"></line>", "1em");

        /// <summary>Camera (change the image).</summary>
    public static readonly RenderFragment Camera = Svg(
        "<path d=\"M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z\"></path><circle cx=\"12\" cy=\"13\" r=\"4\"></circle>", "1em");

    private static RenderFragment Svg(string content, string size, bool fill = false)
    {
        var markup = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 24 24\" fill=\"{(fill ? "currentColor" : "none")}\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">{content}</svg>";
        return builder => builder.AddMarkupContent(0, markup);
    }
}

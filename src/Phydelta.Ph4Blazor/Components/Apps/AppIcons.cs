using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Icons of the application components (#42): Feather (MIT) as decorative inline SVG (<c>aria-hidden</c>) of
/// <c>1em</c>, like <see cref="SortableIcons"/>, so as not to depend on <c>Phydelta.Ph4Blazor.Icons</c>.
/// </summary>
internal static class AppIcons
{
    private const string Inicio = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1em\" height=\"1em\" viewBox=\"0 0 24 24\" fill=\"none\" "
        + "stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">";

    private const string EstrellaForma = "<polygon points=\"12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2\"></polygon></svg>";

    /// <summary>send</summary>
    public static readonly RenderFragment Send = Svg("<line x1=\"22\" y1=\"2\" x2=\"11\" y2=\"13\"></line><polygon points=\"22 2 15 22 11 13 2 9 22 2\"></polygon>");

    /// <summary>smile</summary>
    public static readonly RenderFragment Smile = Svg("<circle cx=\"12\" cy=\"12\" r=\"10\"></circle><path d=\"M8 14s1.5 2 4 2 4-2 4-2\"></path>"
        + "<line x1=\"9\" y1=\"9\" x2=\"9.01\" y2=\"9\"></line><line x1=\"15\" y1=\"9\" x2=\"15.01\" y2=\"9\"></line>");

    /// <summary>star</summary>
    public static readonly RenderFragment Star = b => b.AddMarkupContent(0, Inicio + EstrellaForma);

    /// <summary>star, filled</summary>
    public static readonly RenderFragment StarFilled = b => b.AddMarkupContent(0, Inicio.Replace("fill=\"none\"", "fill=\"currentColor\"", StringComparison.Ordinal) + EstrellaForma);

    /// <summary>paperclip</summary>
    public static readonly RenderFragment Clip = Svg("<path d=\"M21.44 11.05l-9.19 9.19a6 6 0 0 1-8.49-8.49l9.19-9.19a4 4 0 0 1 5.66 5.66l-9.2 9.19a2 2 0 0 1-2.83-2.83l8.49-8.48\"></path>");

    /// <summary>folder</summary>
    public static readonly RenderFragment Folder = Svg("<path d=\"M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z\"></path>");

    /// <summary>file</summary>
    public static readonly RenderFragment File = Svg("<path d=\"M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z\"></path><polyline points=\"13 2 13 9 20 9\"></polyline>");

    /// <summary>file-text</summary>
    public static readonly RenderFragment FileText = Svg("<path d=\"M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z\"></path><polyline points=\"14 2 14 8 20 8\"></polyline>"
        + "<line x1=\"16\" y1=\"13\" x2=\"8\" y2=\"13\"></line><line x1=\"16\" y1=\"17\" x2=\"8\" y2=\"17\"></line><polyline points=\"10 9 9 9 8 9\"></polyline>");

    /// <summary>image</summary>
    public static readonly RenderFragment Image = Svg("<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" ry=\"2\"></rect><circle cx=\"8.5\" cy=\"8.5\" r=\"1.5\"></circle><polyline points=\"21 15 16 10 5 21\"></polyline>");

    /// <summary>film</summary>
    public static readonly RenderFragment Film = Svg("<rect x=\"2\" y=\"2\" width=\"20\" height=\"20\" rx=\"2.18\" ry=\"2.18\"></rect><line x1=\"7\" y1=\"2\" x2=\"7\" y2=\"22\"></line>"
        + "<line x1=\"17\" y1=\"2\" x2=\"17\" y2=\"22\"></line><line x1=\"2\" y1=\"12\" x2=\"22\" y2=\"12\"></line><line x1=\"2\" y1=\"7\" x2=\"7\" y2=\"7\"></line>"
        + "<line x1=\"2\" y1=\"17\" x2=\"7\" y2=\"17\"></line><line x1=\"17\" y1=\"17\" x2=\"22\" y2=\"17\"></line><line x1=\"17\" y1=\"7\" x2=\"22\" y2=\"7\"></line>");

    /// <summary>music</summary>
    public static readonly RenderFragment Music = Svg("<path d=\"M9 18V5l12-2v13\"></path><circle cx=\"6\" cy=\"18\" r=\"3\"></circle><circle cx=\"18\" cy=\"16\" r=\"3\"></circle>");

    /// <summary>archive</summary>
    public static readonly RenderFragment Archive = Svg("<polyline points=\"21 8 21 21 3 21 3 8\"></polyline><rect x=\"1\" y=\"3\" width=\"22\" height=\"5\"></rect><line x1=\"10\" y1=\"12\" x2=\"14\" y2=\"12\"></line>");

    /// <summary>code</summary>
    public static readonly RenderFragment Code = Svg("<polyline points=\"16 18 22 12 16 6\"></polyline><polyline points=\"8 6 2 12 8 18\"></polyline>");

    /// <summary>grid</summary>
    public static readonly RenderFragment Grid = Svg("<rect x=\"3\" y=\"3\" width=\"7\" height=\"7\"></rect><rect x=\"14\" y=\"3\" width=\"7\" height=\"7\"></rect>"
        + "<rect x=\"14\" y=\"14\" width=\"7\" height=\"7\"></rect><rect x=\"3\" y=\"14\" width=\"7\" height=\"7\"></rect>");

    /// <summary>list</summary>
    public static readonly RenderFragment List = Svg("<line x1=\"8\" y1=\"6\" x2=\"21\" y2=\"6\"></line><line x1=\"8\" y1=\"12\" x2=\"21\" y2=\"12\"></line>"
        + "<line x1=\"8\" y1=\"18\" x2=\"21\" y2=\"18\"></line><line x1=\"3\" y1=\"6\" x2=\"3.01\" y2=\"6\"></line><line x1=\"3\" y1=\"12\" x2=\"3.01\" y2=\"12\"></line>"
        + "<line x1=\"3\" y1=\"18\" x2=\"3.01\" y2=\"18\"></line>");

    private static RenderFragment Svg(string contenido) => b => b.AddMarkupContent(0, Inicio + contenido + "</svg>");
}

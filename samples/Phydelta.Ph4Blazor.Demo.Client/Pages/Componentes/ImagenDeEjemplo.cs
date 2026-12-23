namespace Phydelta.Ph4Blazor.Demo.Client.Pages.Componentes;

/// <summary>
/// Sample images for the carousel and lightbox pages: SVG gradients as data URIs (the demo does not copy images from the
/// Phoenix theme to the Bootstrap theme or to the core; as in <c>Tarjetas.razor</c>).
/// </summary>
internal static class ImagenDeEjemplo
{
    /// <summary>
    /// Gradient with a centered text; <paramref name="indice"/> changes the tone and <paramref name="claro"/> lightens it
    /// (with dark text, for the <c>Dark</c> controls).
    /// </summary>
    public static string Svg(int indice, string texto, int ancho = 1200, int alto = 600, bool claro = false)
    {
        var tono = (indice * 53 + 200) % 360;
        var (luz1, luz2, tinta) = claro ? (90, 75, "#222834") : (55, 30, "#fff");
        var tamano = Math.Max(18, alto / 10);
        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="{ancho}" height="{alto}" viewBox="0 0 {ancho} {alto}">
            <defs><linearGradient id="g" x1="0" y1="0" x2="1" y2="1">
            <stop offset="0" stop-color="hsl({tono},65%,{luz1}%)"/><stop offset="1" stop-color="hsl({(tono + 70) % 360},65%,{luz2}%)"/>
            </linearGradient></defs>
            <rect width="100%" height="100%" fill="url(#g)"/>
            <text x="50%" y="50%" fill="{tinta}" font-family="sans-serif" font-size="{tamano}" text-anchor="middle" dominant-baseline="middle">{texto}</text>
            </svg>
            """;
        return "data:image/svg+xml," + Uri.EscapeDataString(svg);
    }
}

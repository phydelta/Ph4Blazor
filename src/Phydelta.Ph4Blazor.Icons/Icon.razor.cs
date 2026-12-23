using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// Icon without JavaScript: inline SVG (<see cref="SvgIconSource"/>, for example <see cref="FeatherIcons"/>) or
/// icon font through CSS classes (<see cref="CssIconSource"/>, for example <see cref="FontAwesomeIcons"/>).
/// Renders the same in Static SSR as in interactive mode.
/// </summary>
/// <example>
/// <code>
/// &lt;Icon Source="FeatherIcons.Bell" Color="Color.Danger" Size="IconSize.Large" /&gt;
/// &lt;Icon Source='@FontAwesomeIcons.Solid("house")' Title="Home" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>Accessibility: without <see cref="Title"/> the icon is decorative (<c>aria-hidden="true"</c>); with it
/// it is exposed as an image (<c>role="img"</c> + <c>aria-label</c>, and also <c>&lt;title&gt;</c> in SVGs).</para>
/// <para>Icons measure <c>1em</c>: they follow the font size and, if the SVG uses <c>currentColor</c>, the
/// text color. <see cref="Size"/> and <see cref="Color"/> are shortcuts; <c>Class</c> and
/// <c>Style</c> also work.</para>
/// </remarks>
public partial class Icon : Ph4ComponentBase
{
    private const string BaseClass = "p4b-icon";

    private IReadOnlyDictionary<string, object>? _svgAttributes;
    private string? _class;
    private string? _style;

    /// <summary>The icon to draw.</summary>
    [Parameter, EditorRequired] public IconSource Source { get; set; } = default!;

    /// <summary>Size relative to the text (by default <see cref="IconSize.Inherit"/>, <c>1em</c>).</summary>
    [Parameter] public IconSize Size { get; set; }

    /// <summary>Icon color (the theme's text color utility); if no value, it inherits the text's.</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>
    /// Alternative text. If set, the icon is no longer decorative and is announced to screen readers
    /// with this text.
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Source is null)
        {
            throw new InvalidOperationException($"{nameof(Icon)} requires the {nameof(Source)} parameter.");
        }

        var clases = new CssBuilder(BaseClass)
            .AddClass(Source switch
            {
                SvgIconSource svg => svg.CssClass,
                CssIconSource css => css.CssClass,
                _ => null,
            })
            .AddClass(SizeClass(Size))
            .AddClass(Color is { } color ? StyleProvider.TextColor(color) : null);
        _class = CombineClass(clases);
        _style = CombineStyle((string?)null);
        _svgAttributes = Source is SvgIconSource fuente ? MergeSvgAttributes(fuente) : null;
    }

    /// <summary>Size class of <c>Icon.razor.css</c>, or <see langword="null"/> for the inherited size.</summary>
    private static string? SizeClass(IconSize size) => size switch
    {
        IconSize.Inherit => null,
        IconSize.ExtraSmall => "p4b-icon-xs",
        IconSize.Small => "p4b-icon-sm",
        IconSize.Large => "p4b-icon-lg",
        IconSize.ExtraLarge => "p4b-icon-xl",
        IconSize.Double => "p4b-icon-2x",
        IconSize.Triple => "p4b-icon-3x",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
    };

    // Priority order: default size (1em) < icon attributes < consumer attributes.
    private Dictionary<string, object> MergeSvgAttributes(SvgIconSource svg)
    {
        var atributos = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
        {
            ["width"] = "1em",
            ["height"] = "1em",
        };
        Copy(svg.Attributes, atributos);
        Copy(AdditionalAttributes, atributos);
        return atributos;

        static void Copy(IReadOnlyDictionary<string, object>? origen, Dictionary<string, object> destino)
        {
            if (origen is null)
            {
                return;
            }

            foreach (var (clave, valor) in origen)
            {
                destino[clave] = valor;
            }
        }
    }
}

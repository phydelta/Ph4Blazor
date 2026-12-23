namespace Phydelta.Ph4Blazor.Icons;

/// <summary>
/// Origin of an icon for <see cref="Icon"/>: an inline SVG (<see cref="SvgIconSource"/>) or one or more
/// CSS classes of an icon font (<see cref="CssIconSource"/>). It is immutable and can be reused.
/// </summary>
/// <remarks>
/// The hierarchy is closed: <see cref="Icon"/> knows how to render exactly these two types. Create your own
/// with <c>IconSource.Svg(...)</c> or <c>IconSource.Css(...)</c>, or use the included sets (<see cref="FeatherIcons"/>,
/// <see cref="FontAwesomeIcons"/>, <see cref="UniconsIcons"/>).
/// </remarks>
public abstract class IconSource
{
    private protected IconSource()
    {
    }

    /// <summary>Creates an inline SVG icon (see <see cref="SvgIconSource"/>).</summary>
    /// <param name="content">Inner markup of the <c>&lt;svg&gt;</c>, trusted (inserted without encoding).</param>
    /// <param name="viewBox">The <c>viewBox</c> attribute.</param>
    /// <param name="cssClass">The icon's own classes, optional.</param>
    /// <param name="attributes">Presentation attributes of the <c>&lt;svg&gt;</c>, optional.</param>
    public static SvgIconSource Svg(
        string content,
        string viewBox = SvgIconSource.DefaultViewBox,
        string? cssClass = null,
        IReadOnlyDictionary<string, object>? attributes = null) =>
        new(content, viewBox, cssClass, attributes);

    /// <summary>Creates a CSS-class icon font icon (<c>"fa-solid fa-house"</c>, <c>"uil uil-bell"</c>…).</summary>
    /// <param name="cssClass">Icon classes, separated by spaces.</param>
    public static CssIconSource Css(string cssClass) => new(cssClass);
}

/// <summary>
/// Inline SVG icon: <see cref="Icon"/> renders <c>&lt;svg viewBox="…"&gt;</c> with <see cref="Content"/>
/// inside. It works in Static SSR and in interactive mode without JavaScript, and inherits the text color if the
/// SVG uses <c>currentColor</c>.
/// </summary>
public sealed class SvgIconSource : IconSource
{
    /// <summary><c>viewBox</c> default (24 × 24, the Feather one).</summary>
    public const string DefaultViewBox = "0 0 24 24";

    /// <summary>Creates an inline SVG icon.</summary>
    /// <param name="content">
    /// Inner markup of the <c>&lt;svg&gt;</c> (<c>&lt;path d="…"/&gt;</c>…). It is inserted as is, without
    /// encoding: <b>never</b> pass content that comes from the user.
    /// </param>
    /// <param name="viewBox">Atributo <c>viewBox</c>.</param>
    /// <param name="cssClass">Own classes of the icon (<c>"feather feather-home"</c>), optional.</param>
    /// <param name="attributes">
    /// Presentation attributes of the <c>&lt;svg&gt;</c> (<c>fill</c>, <c>stroke</c>, <c>stroke-width</c>…),
    /// optional. Attributes passed by the component's consumer take precedence over these.
    /// </param>
    public SvgIconSource(
        string content,
        string viewBox = DefaultViewBox,
        string? cssClass = null,
        IReadOnlyDictionary<string, object>? attributes = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(viewBox);
        Content = content;
        ViewBox = viewBox;
        CssClass = cssClass;
        Attributes = attributes;
    }

    /// <summary>Inner markup of the <c>&lt;svg&gt;</c> (trusted: inserted without encoding).</summary>
    public string Content { get; }

    /// <summary>The <c>viewBox</c> attribute.</summary>
    public string ViewBox { get; }

    /// <summary>Own classes of the icon, or <see langword="null"/>.</summary>
    public string? CssClass { get; }

    /// <summary>Presentation attributes of the <c>&lt;svg&gt;</c>, or <see langword="null"/>.</summary>
    public IReadOnlyDictionary<string, object>? Attributes { get; }
}

/// <summary>
/// Icon from a CSS-class icon font: <see cref="Icon"/> renders
/// <c>&lt;span class="fa-solid fa-house"&gt;&lt;/span&gt;</c>. The font's style sheet is loaded by the
/// application (see <see cref="FontAwesomeIcons.StylesheetPath"/>).
/// </summary>
public sealed class CssIconSource : IconSource
{
    /// <summary>Creates a CSS-class icon.</summary>
    /// <param name="cssClass">Icon classes, separated by spaces.</param>
    public CssIconSource(string cssClass)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cssClass);
        CssClass = cssClass;
    }

    /// <summary>Icon classes.</summary>
    public string CssClass { get; }
}

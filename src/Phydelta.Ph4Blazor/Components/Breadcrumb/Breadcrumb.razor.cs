using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Breadcrumb trail ("breadcrumbs"): <c>&lt;nav aria-label&gt;&lt;ol class="breadcrumb"&gt;</c> with the
/// position of the page in the hierarchy. The items come from <see cref="Items"/> (the last one is the current
/// page) or from <see cref="BreadcrumbItem"/> in <see cref="ChildContent"/>.
/// </summary>
/// <remarks>
/// <para>Works in all render modes, including Static SSR: they are plain links.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;nav&gt;</c>; the list classes (<c>mb-0</c>…) go in <see cref="ListClass"/>.</para>
/// <para>The divider is changed with the theme's CSS property (<c>--bs-breadcrumb-divider</c> with the
/// Bootstrap theme; a theme may use another one, according to <see cref="IStyleProvider.BreadcrumbDividerProperty"/>).</para>
/// <para><i>Content Security Policy</i>: <see cref="Divider"/> and <see cref="DividerCss"/> put that property in a
/// <c>style</c> attribute, which needs <c>style-src-attr 'unsafe-inline'</c>; with a stricter CSP, define it in
/// your own stylesheet (see <c>docs/csp.md</c>).</para>
/// </remarks>
public partial class Breadcrumb
{
    /// <summary>
    /// Items of the breadcrumb, in order; the last one is the current page (<c>aria-current="page"</c>, no link). They
    /// are rendered before <see cref="ChildContent"/>.
    /// </summary>
    [Parameter] public IEnumerable<BreadcrumbItemModel>? Items { get; set; }

    /// <summary><see cref="BreadcrumbItem"/> elements (marks the current one with <see cref="BreadcrumbItem.Active"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the <c>&lt;nav&gt;</c>. If not set, the localized text (<see cref="Ph4TextKeys.BreadcrumbAriaLabel"/>).</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>
    /// Divider text (<c>&gt;</c>, <c>&gt;&gt;</c>, <c>|</c>…); it is wrapped in quotes as a CSS string.
    /// <see langword="null"/> for the theme's divider.
    /// </summary>
    [Parameter] public string? Divider { get; set; }

    /// <summary>
    /// Literal CSS value of the divider (<c>url("data:image/svg+xml,…")</c>, <c>none</c>…); takes priority over
    /// <see cref="Divider"/>.
    /// </summary>
    [Parameter] public string? DividerCss { get; set; }

    /// <summary>Additional classes of the <c>&lt;ol class="breadcrumb"&gt;</c> list.</summary>
    [Parameter] public string? ListClass { get; set; }

    private string? Estilo => CombineStyle(new StyleBuilder()
        .AddStyle(StyleProvider.BreadcrumbDividerProperty(), DividerCss ?? CssString(Divider)));

    /// <summary>Converts text to a single-quoted CSS string: <c>&gt;</c> becomes <c>'&gt;'</c>.</summary>
    internal static string? CssString(string? texto) =>
        texto is null ? null : "'" + texto.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("'", "\\'", StringComparison.Ordinal) + "'";
}

using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// HTML table with the Bootstrap styles: <c>&lt;table class="table"&gt;</c>
/// with color variant, striped rows or columns, highlight on hover, borders, compact size and a
/// wrapper with horizontal scrolling. The content (<c>&lt;thead&gt;</c>, <c>&lt;tbody&gt;</c>…) is written by the
/// consumer.
/// </summary>
/// <remarks>
/// <para>To color or highlight a row or a cell, ask the theme for the class:
/// <c>class="@StyleProvider.TableVariant(Color.Primary)"</c> or <c>TableActive()</c> (with
/// <c>@inject IStyleProvider StyleProvider</c>).</para>
/// <para><b>Render modes.</b> Markup only: the same in Static SSR, prerendering and interactive. To sort, search,
/// page or select rows, use <see cref="DataTable{TItem}"/>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;table&gt;</c>; the classes of the responsive wrapper go in <see cref="WrapperClass"/>.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;Table Striped="true" Hover="true" Responsive="Breakpoint.ExtraSmall"&gt;
///   &lt;thead&gt;&lt;tr&gt;&lt;th scope="col"&gt;#&lt;/th&gt;&lt;th scope="col"&gt;Name&lt;/th&gt;&lt;/tr&gt;&lt;/thead&gt;
///   &lt;tbody&gt;&lt;tr&gt;&lt;th scope="row"&gt;1&lt;/th&gt;&lt;td&gt;Mark&lt;/td&gt;&lt;/tr&gt;&lt;/tbody&gt;
/// &lt;/Table&gt;
/// </code>
/// </example>
public partial class Table
{
    /// <summary>Content of the table: <c>&lt;thead&gt;</c>, <c>&lt;tbody&gt;</c>, <c>&lt;tfoot&gt;</c>…</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Table title (<c>&lt;caption&gt;</c>), its accessible name.</summary>
    [Parameter] public RenderFragment? Caption { get; set; }

    /// <summary>Places the <see cref="Caption"/> above the table (<c>caption-top</c>); by default it goes below.</summary>
    [Parameter] public bool CaptionTop { get; set; }

    /// <summary>Color variant of the whole table (<c>table-dark</c>, <c>table-primary</c>…).</summary>
    [Parameter] public Color? Color { get; set; }

    /// <summary>Striped rows (<c>table-striped</c>).</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Striped columns (<c>table-striped-columns</c>).</summary>
    [Parameter] public bool StripedColumns { get; set; }

    /// <summary>Highlights the row under the pointer (<c>table-hover</c>).</summary>
    [Parameter] public bool Hover { get; set; }

    /// <summary>Borders on all sides of the cells (<c>table-bordered</c>).</summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>No borders (<c>table-borderless</c>).</summary>
    [Parameter] public bool Borderless { get; set; }

    /// <summary>Compact: half the padding in the cells (<c>table-sm</c>).</summary>
    [Parameter] public bool Small { get; set; }

    /// <summary>
    /// Wraps the table in a container with horizontal scrolling so it does not overflow on narrow screens: the width up
    /// to which it scrolls (<c>table-responsive-md</c>…), or <see cref="Breakpoint.ExtraSmall"/> to scroll at all
    /// widths (<c>table-responsive</c>). By default, <see langword="null"/>: no container.
    /// </summary>
    [Parameter] public Breakpoint? Responsive { get; set; }

    /// <summary>Additional classes of the responsive wrapper (with <see cref="Responsive"/>).</summary>
    [Parameter] public string? WrapperClass { get; set; }

    private string? Clases =>
        CombineClass(StyleProvider.Table(Color, Striped, StripedColumns, Hover, Bordered, Borderless, Small));
}

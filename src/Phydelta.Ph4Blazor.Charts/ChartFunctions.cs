namespace Phydelta.Ph4Blazor.Charts;

/// <summary>
/// Named functions for the options (options are JSON and cannot carry functions): a string
/// <c>p4b:&lt;name&gt;</c> anywhere in the options is replaced in the browser by the registered function.
/// </summary>
/// <remarks>
/// <para>To register your own, from an application JS module:</para>
/// <code>
/// import { registerFunction } from './_content/Phydelta.Ph4Blazor.Charts/EChart.razor.js';
/// registerFunction('euros', v =&gt; `${v} €`);   // in C#: Formatter = ChartFunctions.Named("euros")
/// </code>
/// <para>Series tooltips build their HTML with DOM nodes (without <c>innerHTML</c> or <c>style</c> attributes): the
/// data text is escaped and they work under a strict CSP.</para>
/// </remarks>
public static class ChartFunctions
{
    /// <summary>Reference to a registered function: <c>p4b:{name}</c>.</summary>
    public static string Named(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return "p4b:" + name;
    }

    /// <summary>
    /// Tooltip for <c>trigger: "axis"</c>: the axis value (dates, with the short date of the language, such as
    /// "Nov 12, 2026") and one row per series with the color marker, the name, and the value.
    /// </summary>
    public const string Tooltip = "p4b:tooltip";

    /// <summary>Item tooltip (<c>trigger: "item"</c>): one row with the color marker, the name, and the value.</summary>
    public const string TooltipItem = "p4b:tooltip-item";

    /// <summary>
    /// Tooltip position: next to the pointer, to its right and above, and always inside the chart (if it does not fit
    /// on the right it goes to the left; if it does not fit above, below).
    /// </summary>
    public const string TooltipPosition = "p4b:tooltip-position";

    /// <summary>Abbreviated label of three characters (months: "January" → "Jan").</summary>
    public const string Abbreviate3 = "p4b:abbr3";

    /// <summary>Number with thousands separators according to the document's language (<c>Intl.NumberFormat</c>).</summary>
    public const string Number = "p4b:number";

    /// <summary>Thousands abbreviated with "k" (150000 → "150k"; values below 1000 unchanged).</summary>
    public const string Thousands = "p4b:thousands";

    /// <summary>Value followed by "%".</summary>
    public const string Percent = "p4b:percent";
}

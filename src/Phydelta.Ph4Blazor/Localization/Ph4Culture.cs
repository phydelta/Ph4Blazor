using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Sets the culture of the Ph4Blazor components inside it (ADR-007, "Local culture"): their internal texts
/// (<see cref="Localization.IPh4Texts"/>), the composite formats (<c>"{0} of {1}"</c>, es: <c>"{0} de {1}"</c>), the dates
/// and numbers they paint, and the validation messages of the authentication forms. Outside, <see cref="CultureInfo.CurrentUICulture"/>
/// and <see cref="CultureInfo.CurrentCulture"/> still apply.
/// </summary>
/// <remarks>
/// <code>
/// &lt;Ph4Culture Culture="en"&gt;
/// &lt;Pagination TotalPages="10" @bind-CurrentPage="page" /&gt;   @* "Previous", "Next", "Page 3"… *@
/// &lt;/Ph4Culture&gt;
/// </code>
/// <para>It does not change the thread's culture or affect the application's own content: only the components of the
/// library (those that inherit from <see cref="Ph4ComponentBase"/>, and <see cref="InputPassword"/>). To translate an
/// entire application, set the application's culture (see <c>docs/localization.md</c>).</para>
/// <para>Without <see cref="Culture"/> or <see cref="CultureInfo"/> nothing changes: the inside follows the culture of
/// the outside (that of an outer <see cref="Ph4Culture"/>, or the current one). When nested, the innermost one takes priority.</para>
/// <para><b>Render modes.</b> It works the same in all of them: it is a cascading value (<see cref="CascadingValue{TValue}"/>,
/// named <see cref="CascadingValueName"/>) that does not cross <c>@rendermode</c> boundaries, like any cascading value.
/// In Static SSR the culture is that of the request (for example, from a URL parameter); with interactivity, changing
/// the parameter repaints the inside immediately. Validation messages already shown are updated at the next
/// validation.</para>
/// </remarks>
public sealed class Ph4Culture : ComponentBase
{
    /// <summary>Name of the cascading value (a <see cref="System.Globalization.CultureInfo"/>) that the components receive.</summary>
    public const string CascadingValueName = "Phydelta.Ph4Blazor.Culture";

    private CultureInfo? _culture;

    /// <summary>
    /// Name of the culture (<c>"en"</c>, <c>"en-US"</c>, <c>"es-ES"</c>…), for texts and formats. It is ignored if
    /// <see cref="CultureInfo"/> is given. If not set, the outer one.
    /// </summary>
    /// <exception cref="CultureNotFoundException">The name is not a valid culture.</exception>
    [Parameter] public string? Culture { get; set; }

    /// <summary>Culture for texts and formats; takes priority over <see cref="Culture"/>.</summary>
    [Parameter] public CultureInfo? CultureInfo { get; set; }

    /// <summary>Content to which the culture applies.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    // That of an outer Ph4Culture: without a culture of its own, it is respected.
    [CascadingParameter(Name = CascadingValueName)] private CultureInfo? OuterCulture { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet() =>
        _culture = CultureInfo
            ?? (string.IsNullOrEmpty(Culture) ? null : System.Globalization.CultureInfo.GetCultureInfo(Culture))
            ?? OuterCulture;

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<CascadingValue<CultureInfo?>>(0);
        builder.AddComponentParameter(1, nameof(CascadingValue<CultureInfo?>.Name), CascadingValueName);
        builder.AddComponentParameter(2, nameof(CascadingValue<CultureInfo?>.Value), _culture);
        builder.AddComponentParameter(3, nameof(CascadingValue<CultureInfo?>.ChildContent), ChildContent);
        builder.CloseComponent();
    }
}

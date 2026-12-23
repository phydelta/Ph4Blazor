using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Footer of the content area: a <c>&lt;footer class="footer"&gt;</c> fixed to the bottom of
/// <c>.content</c>, with text at the start (<see cref="ChildContent"/>) and optional text at the end
/// (<see cref="End"/>, e.g. the version). It goes in the <c>Footer</c> parameter of <see cref="Ph4Layout"/>.
/// </summary>
/// <remarks>
/// <para>Markup only: works the same in all render modes, including Static SSR.</para>
/// <para>Accessibility: it is a <c>&lt;footer&gt;</c> inside <c>&lt;main&gt;</c>, so it does not create the
/// <c>contentinfo</c> landmark of the page.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the
/// <c>&lt;footer&gt;</c>.</para>
/// </remarks>
public partial class Ph4Footer
{
    /// <summary>Text at the start (e.g. the thanks and the copyright).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Text at the end (e.g. the version). Without it there is only one column.</summary>
    [Parameter] public RenderFragment? End { get; set; }
}

using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Default icons of the <see cref="Wizard"/>: inline SVG from Feather (MIT), like those of the authentication forms,
/// so as not to depend on <c>Phydelta.Ph4Blazor.Icons</c>. Decorative (<c>aria-hidden</c>).
/// </summary>
internal static class WizardIcons
{
    public static readonly RenderFragment Check = AuthIcons.Svg("<polyline points=\"20 6 9 17 4 12\"></polyline>");

    public static readonly RenderFragment ChevronLeft = AuthIcons.Svg("<polyline points=\"15 18 9 12 15 6\"></polyline>", 12);

    public static readonly RenderFragment ChevronRight = AuthIcons.Svg("<polyline points=\"9 18 15 12 9 6\"></polyline>", 12);
}

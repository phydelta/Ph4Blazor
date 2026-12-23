namespace Phydelta.Ph4Blazor;

/// <summary>
/// Light/dark switch (designed for the top bar), bound to
/// <see cref="ThemeState"/>. It is a <c>&lt;button role="switch"&gt;</c> with <c>aria-checked</c> (checked in dark
/// mode) inside a container with the theme's classes.
/// </summary>
/// <remarks>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/>, and <see cref="Ph4ComponentBase.AdditionalAttributes"/> are applied
/// to the <c>&lt;button&gt;</c>, which is the element with semantics.</para>
/// <para>In <see cref="ColorScheme.Auto"/> it reflects the effective scheme and, when pressed, sets light or dark.</para>
/// <para>In the top bar (#28): inside <see cref="NavbarIcons"/> it is wrapped in its
/// <c>&lt;li class="nav-item"&gt;</c> and, with the narrow bar, uses the narrow variant
/// (small icon and the text <see cref="SlimLightText"/>/<see cref="SlimDarkText"/>); it is
/// forced with <see cref="Slim"/>.</para>
/// <para>It works in all render modes: without interactivity (Static SSR or before prerendering
/// starts) it is handled by the script of <see cref="ThemeInitScript"/>.</para>
/// </remarks>
public partial class ThemeToggle
{
}

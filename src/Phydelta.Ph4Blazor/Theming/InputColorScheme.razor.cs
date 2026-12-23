namespace Phydelta.Ph4Blazor;

/// <summary>
/// Color scheme selector (light, dark, or automatic), like the <em>Color scheme</em> block of the customization
/// panel: a <c>role="radiogroup"</c> with three radios.
/// </summary>
/// <remarks>
/// <para>Two uses: <b>bound to <see cref="ThemeState"/></b> (no parameters: shows and changes the current theme)
/// or <b>controlled</b> with <c>@bind-Value</c> (<see cref="Value"/>/<see cref="ValueChanged"/>: it only notifies,
/// for example inside a preferences form).</para>
/// <para>Bound to <see cref="ThemeState"/> it also works without interactivity thanks to the script of
/// <see cref="ThemeInitScript"/> (also during prerendering, until interactivity starts); the controlled mode
/// requires interactivity: in Static SSR its radios are rendered disabled.</para>
/// </remarks>
public partial class InputColorScheme
{
}

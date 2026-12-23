namespace Phydelta.Ph4Blazor;

/// <summary>
/// Close button (<c>btn-close</c>): an X without visible text, with <c>aria-label</c> ("Close" (es: "Cerrar") by default).
/// </summary>
/// <example>
/// <code>
/// &lt;CloseButton OnClick="Close" /&gt;
/// &lt;CloseButton White="true" AriaLabel="Close the alert" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <see cref="OnClick"/> requires interactivity: in Static SSR, if it has a handler, the button is rendered
/// <c>disabled</c> (there is no X that does nothing). Without <see cref="OnClick"/> the markup is the same in all
/// modes (for example, for your own scripts with <c>data-*</c> attributes).
/// </remarks>
public partial class CloseButton
{
}

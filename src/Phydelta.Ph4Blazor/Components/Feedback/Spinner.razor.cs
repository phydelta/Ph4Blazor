namespace Phydelta.Ph4Blazor;

/// <summary>
/// Loading indicator (<c>spinner-border</c> or <c>spinner-grow</c>) with <c>role="status"</c> and hidden text for
/// screen readers.
/// </summary>
/// <example>
/// <code>
/// &lt;Spinner /&gt;
/// &lt;Spinner Type="SpinnerType.Grow" Color="Color.Success" Size="Size.Small" Label="Saving..." /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>It is rendered as a <c>&lt;span&gt;</c> (Bootstrap uses <c>&lt;div&gt;</c>) so that it is also valid inside
/// a button or a paragraph; the classes display it as <c>inline-block</c> all the same.</para>
/// <para>Markup and CSS only: works the same in Static SSR as with interactivity. For a busy button, better
/// <see cref="Button.Loading"/>.</para>
/// </remarks>
public partial class Spinner
{
}

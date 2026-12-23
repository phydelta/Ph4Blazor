namespace Phydelta.Ph4Blazor;

/// <summary>
/// Placeholder (<c>placeholder</c>) to indicate that content is loading. To animate it, put it
/// inside a <see cref="PlaceholderGroup"/>.
/// </summary>
/// <example>
/// <code>
/// &lt;PlaceholderGroup TagName="p"&gt;
///   &lt;Placeholder Columns="7" /&gt; &lt;Placeholder Columns="4" Color="Color.Primary" Size="PlaceholderSize.Large" /&gt;
/// &lt;/PlaceholderGroup&gt;
/// </code>
/// </example>
/// <remarks>
/// It is decorative (<c>aria-hidden="true"</c>): it tells screen readers that the container is loading, for
/// example with <c>aria-busy="true"</c> or a <see cref="Spinner"/>.
/// <para>Markup and CSS only: works the same in Static SSR as with interactivity.</para>
/// </remarks>
public partial class Placeholder
{
}

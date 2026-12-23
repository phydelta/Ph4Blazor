using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Container that animates the <see cref="Placeholder"/> items inside it (<c>placeholder-glow</c> or <c>placeholder-wave</c>).
/// </summary>
/// <example>
/// <code>
/// &lt;PlaceholderGroup TagName="h5" Class="card-title"&gt;&lt;Placeholder Columns="6" /&gt;&lt;/PlaceholderGroup&gt;
/// &lt;PlaceholderGroup Animation="PlaceholderAnimation.Wave"&gt;&lt;Placeholder Columns="12" /&gt;&lt;/PlaceholderGroup&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The animation is CSS (it respects <c>prefers-reduced-motion</c>): it works the same in Static SSR as with
/// interactivity.</para>
/// </remarks>
public class PlaceholderGroup : Ph4ComponentBase
{
    /// <summary>Placeholders (and the rest of the content) of the group.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Animation (default <see cref="PlaceholderAnimation.Glow"/>).</summary>
    [Parameter] public PlaceholderAnimation Animation { get; set; }

    /// <summary>
    /// HTML element of the container (default <c>div</c>); for example <c>p</c> or <c>h5</c> to keep the
    /// semantics and font size of the content it replaces.
    /// </summary>
    [Parameter] public string TagName { get; set; } = "div";

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (string.IsNullOrWhiteSpace(TagName))
        {
            throw new InvalidOperationException($"{nameof(PlaceholderGroup)}.{nameof(TagName)} cannot be empty.");
        }
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.OpenElement(0, TagName);
        builder.AddMultipleAttributes(1, AdditionalAttributes);
        builder.AddAttribute(2, "id", Id);
        builder.AddAttribute(3, "class", CombineClass(StyleProvider.PlaceholderGroup(Animation)));
        builder.AddAttribute(4, "style", CombineStyle((string?)null));
        builder.AddContent(5, ChildContent);
        builder.CloseElement();
    }
}

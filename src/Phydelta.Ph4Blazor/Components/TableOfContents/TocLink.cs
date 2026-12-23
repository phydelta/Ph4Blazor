using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Link of an entry of <see cref="TableOfContents"/>: an anchor to the section, which registers with the cascading
/// <see cref="Scrollspy"/> (like <see cref="NavItem"/>) and is marked active while its section is being viewed.
/// </summary>
internal sealed class TocLink : Ph4ComponentBase, IDisposable
{
    private ScrollspyLink? _scrollspyLink;
    private string _href = "";

    /// <summary>Id of the section (without <c>#</c>).</summary>
    [Parameter, EditorRequired] public string Section { get; set; } = "";

    /// <summary>Text of the link.</summary>
    [Parameter] public string? Text { get; set; }

    [CascadingParameter] private Scrollspy? Scrollspy { get; set; }

    private bool IsActive => _scrollspyLink?.IsActive == true;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _href = "#" + Uri.EscapeDataString(Section);
        if (Scrollspy is not null || _scrollspyLink is not null)
        {
            (_scrollspyLink ??= new ScrollspyLink(StateHasChanged)).Update(Scrollspy, _href);
        }
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var active = IsActive;
        builder.OpenElement(0, "a");
        builder.AddAttribute(1, "class", StyleProvider.TableOfContentsLink(active));
        builder.AddAttribute(2, "href", ResolveAnchorHref(_href));
        builder.AddAttribute(3, "aria-current", active ? "true" : null);
        builder.AddContent(4, Text);
        builder.CloseElement();
    }

    /// <inheritdoc />
    public void Dispose() => _scrollspyLink?.Release();
}

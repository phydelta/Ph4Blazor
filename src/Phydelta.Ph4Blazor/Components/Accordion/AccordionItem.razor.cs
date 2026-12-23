using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of an <see cref="Accordion"/>: a header with the button that opens and closes it, and its content
/// (<c>accordion-body</c>) inside a <see cref="Collapse"/>.
/// </summary>
/// <remarks>
/// <para>Render modes: see <see cref="Accordion"/>. With interactivity it opens and closes with its button and with
/// <c>@bind-Expanded</c>; in Static SSR it is a <c>&lt;details&gt;</c>, open if <see cref="Expanded"/>, and the
/// browser opens and closes it (the server does not know).</para>
/// <para>Accessibility: the button has <c>aria-expanded</c> and <c>aria-controls</c>; the content is a region
/// (<c>role="region"</c>) with <c>aria-labelledby</c> pointing to the button. The <c>id</c>s are generated if
/// <see cref="Ph4ComponentBase.Id"/> is not set (with it they are <c>{Id}-button</c> and <c>{Id}-collapse</c>).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the element (<c>accordion-item</c>).</para>
/// </remarks>
public partial class AccordionItem
{
    private string? _buttonId;
    private string? _collapseId;
    private bool _expanded;
    private bool _initialized;
    private bool _lastExpanded;

    [CascadingParameter] private Accordion? Parent { get; set; }

    /// <summary>Content of the item (inside <c>accordion-body</c>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Button title. <see cref="TitleContent"/> takes priority.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Button content (text with icons, badges…); replaces <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Whether it is open. Bind it with <c>@bind-Expanded</c> to be notified of changes.</summary>
    [Parameter] public bool Expanded { get; set; }

    /// <summary>
    /// Raised when it opens or closes, also when it closes because another one was opened (requires
    /// interactivity).
    /// </summary>
    [Parameter] public EventCallback<bool> ExpandedChanged { get; set; }

    /// <summary>Heading level; if not set, that of <see cref="Accordion.HeadingLevel"/> (2).</summary>
    [Parameter] public int? HeadingLevel { get; set; }

    /// <summary>Additional classes for the body (<c>accordion-body</c>).</summary>
    [Parameter] public string? BodyClass { get; set; }

    /// <summary>Whether it is open (or opening).</summary>
    public bool IsExpanded => _expanded;

    /// <summary>Opens it (and closes the others if the accordion is not <see cref="Accordion.AlwaysOpen"/>).</summary>
    public Task ShowAsync() => SetExpandedAsync(true);

    /// <summary>Closes it.</summary>
    public Task HideAsync() => SetExpandedAsync(false);

    /// <summary>Opens it if closed, and closes it if open.</summary>
    public Task ToggleAsync() => SetExpandedAsync(!_expanded);

    private string? ItemClass => CombineClass(StyleProvider.AccordionItem());

    private string? ItemStyle => CombineStyle((string?)null);

    private string BodyClasses => new CssBuilder(StyleProvider.AccordionBody()).AddClass(BodyClass).Build()!;

    private string CollapseClass => new CssBuilder(StyleProvider.AccordionCollapse())
        .AddClass(StyleProvider.Collapse())
        .AddClass("show")
        .Build()!;

    private int Level => HeadingLevel ?? Parent?.HeadingLevel ?? 2;

    /// <inheritdoc />
    protected override void OnInitialized() => Parent?.Register(this);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Level is < 1 or > 6)
        {
            throw new InvalidOperationException($"{nameof(AccordionItem)}.{nameof(HeadingLevel)} must be between 1 and 6.");
        }

        if (Id is not null || _buttonId is null)
        {
            var baseId = Id ?? ElementIds.Next("accordion-item");
            _buttonId = $"{baseId}-button";
            _collapseId = $"{baseId}-collapse";
        }

        if (!_initialized)
        {
            _initialized = true;
            _lastExpanded = _expanded = Expanded;
        }
        else if (Expanded != _lastExpanded)
        {
            _lastExpanded = Expanded;
            _expanded = Expanded;
        }
    }

    private async Task SetExpandedAsync(bool expanded)
    {
        if (expanded == _expanded)
        {
            return;
        }

        _expanded = expanded;
        StateHasChanged();
        if (expanded && Parent is not null)
        {
            await Parent.ItemOpeningAsync(this);
        }
        await ExpandedChanged.InvokeAsync(expanded);
    }

    private Task OnButtonClickAsync(MouseEventArgs args) => ToggleAsync();

    private void RenderTitle(RenderTreeBuilder builder)
    {
        if (TitleContent is not null)
        {
            builder.AddContent(0, TitleContent);
        }
        else
        {
            builder.AddContent(1, Title);
        }
    }

    private void RenderHeader(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, $"h{Level}");
        builder.AddAttribute(1, "class", StyleProvider.AccordionHeader());
        builder.OpenElement(2, "button");
        builder.AddAttribute(3, "id", _buttonId);
        builder.AddAttribute(4, "class", StyleProvider.AccordionButton(collapsed: !_expanded));
        builder.AddAttribute(5, "type", "button");
        builder.AddAttribute(6, "aria-expanded", _expanded ? "true" : "false");
        builder.AddAttribute(7, "aria-controls", _collapseId);
        builder.AddAttribute(8, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, OnButtonClickAsync));
        builder.AddContent(9, RenderTitle);
        builder.CloseElement();
        builder.CloseElement();
    }

    /// <inheritdoc />
    public void Dispose() => Parent?.Unregister(this);
}

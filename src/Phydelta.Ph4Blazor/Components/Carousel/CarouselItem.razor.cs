using Microsoft.AspNetCore.Components;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Slide of a <see cref="Carousel"/> (<c>carousel-item</c>): an image or other content and, optionally, a
/// text on top (<see cref="Caption"/>, <c>carousel-caption</c>).
/// </summary>
/// <remarks>
/// <para>The state classes (<c>active</c> and the animation ones) are set by the carousel. Accessibility:
/// <c>role="group"</c>, <c>aria-roledescription="slide"</c> and <c>aria-label</c> "N of M"
/// (<see cref="Carousel.SlideLabelFormat"/>) unless <see cref="AriaLabel"/> is given.</para>
/// <para>Render modes: markup only; works the same in all of them (see <see cref="Carousel"/>).</para>
/// </remarks>
public partial class CarouselItem
{
    [CascadingParameter] private Carousel? Parent { get; set; }

    /// <summary>Slide content, usually an image with <c>d-block w-100</c>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Text over the slide (<c>carousel-caption</c>), such as a title and a paragraph.</summary>
    [Parameter] public RenderFragment? Caption { get; set; }

    /// <summary>Additional classes of the text, such as <c>d-none d-md-block</c> to hide it on small screens.</summary>
    [Parameter] public string? CaptionClass { get; set; }

    /// <summary>Time this slide is shown when the carousel moves on its own (<c>data-bs-interval</c>); by default, the carousel's.</summary>
    [Parameter] public TimeSpan? Interval { get; set; }

    /// <summary>Accessible name of the slide; by default "N of M".</summary>
    [Parameter] public string? AriaLabel { get; set; }

    internal ElementReference Element { get; private set; }

    private string CaptionClasses => new CssBuilder(StyleProvider.CarouselCaption()).AddClass(CaptionClass).Build()!;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(CarouselItem)} must be inside a {nameof(Carousel)}.");
        }

        Parent.Register(this);
    }

    internal void Refresh() => StateHasChanged();

    /// <inheritdoc />
    public void Dispose() => Parent?.Unregister(this);
}

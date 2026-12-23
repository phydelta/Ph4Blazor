using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Item of a <see cref="Nav"/>: an <c>&lt;li class="nav-item"&gt;</c> with a link (<see cref="Href"/>) or, without
/// one, a <c>&lt;button&gt;</c> (<c>nav-link</c>).
/// </summary>
/// <remarks>
/// <para>It is called <c>NavItem</c> (and not <c>NavLink</c>) so as not to clash with
/// <see cref="Microsoft.AspNetCore.Components.Routing.NavLink"/>. Like it, it can be marked active only according to the
/// current URL, with <see cref="Match"/>.</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the link or
/// button (the element with semantics); the classes of the <c>&lt;li&gt;</c> are set with <see cref="ItemClass"/>.</para>
/// <para>Render modes: with <see cref="Href"/> it works in Static SSR (also <see cref="Match"/>, which reads the URL
/// of the request). <see cref="OnClick"/> requires interactivity: in Static SSR an item without <see cref="Href"/> and
/// with <see cref="OnClick"/> is rendered as a <b>disabled</b> button (<c>disabled</c> attribute, which Bootstrap
/// already paints as disabled with <c>.nav-link:disabled</c>). Use <see cref="Href"/> so that it works without
/// interactivity. In prerendering it is rendered enabled, as in interactive mode.</para>
/// <para>Accessibility: the active one has <c>aria-current="page"</c>; a disabled link loses the <c>href</c> and has
/// <c>aria-disabled="true"</c> and <c>tabindex="-1"</c>; a disabled button uses <c>disabled</c>.</para>
/// <para>Inside a <see cref="Scrollspy"/>, a link to an anchor (<c>Href="#section"</c>) is marked active, with
/// <c>aria-current="true"</c>, while its section is visible.</para>
/// </remarks>
public partial class NavItem
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private bool _matches;
    private bool _subscribed;
    private ScrollspyLink? _scrollspyLink;

    /// <summary>Text (or content) of the item.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>URL: the item is a link. Without it, it is a button.</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Current item (<c>active</c> and <c>aria-current="page"</c>).</summary>
    [Parameter] public bool Active { get; set; }

    /// <summary>
    /// If set, the item is also active when the current URL matches <see cref="Href"/>
    /// (<see cref="NavLinkMatch.All"/>: the whole path, without query or fragment; <see cref="NavLinkMatch.Prefix"/>:
    /// the path starts with it), like <see cref="Microsoft.AspNetCore.Components.Routing.NavLink"/>.
    /// </summary>
    [Parameter] public NavLinkMatch? Match { get; set; }

    /// <summary>Disabled item.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Additional classes of the <c>&lt;li class="nav-item"&gt;</c>.</summary>
    [Parameter] public string? ItemClass { get; set; }

    /// <summary>When clicked, if not disabled (requires interactivity).</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    // Scrollspy (#18): inside one, a link to an anchor is active while its section is visible.
    [CascadingParameter] private Scrollspy? Scrollspy { get; set; }

    private bool IsSpyActive => _scrollspyLink?.IsActive == true;

    private bool IsActive => Active || _matches || IsSpyActive;

    // In Static SSR the click never arrives: the button must not look usable.
    private bool IsButtonDisabled => Disabled || (OnClick.HasDelegate && IsStaticRendering);

    // The current page is "page"; the active section of a Scrollspy is "true" (a place within the page).
    private string? AriaCurrent => Active || _matches ? "page" : IsSpyActive ? "true" : null;

    private string ItemClasses => new CssBuilder(StyleProvider.NavItem()).AddClass(ItemClass).Build()!;

    private string? LinkClasses => CombineClass(StyleProvider.NavLink(IsActive, Disabled));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Match is not null && !_subscribed)
        {
            Navigation.LocationChanged += OnLocationChanged;
            _subscribed = true;
        }

        _matches = ComputeMatch(Navigation.Uri);

        if (Scrollspy is not null || _scrollspyLink is not null)
        {
            (_scrollspyLink ??= new ScrollspyLink(StateHasChanged)).Update(Scrollspy, Href);
        }
    }

    private bool ComputeMatch(string currentUri)
    {
        if (Match is not { } match || Href is null)
        {
            return false;
        }

        return UrlMatcher.Matches(
            UrlMatcher.PathOf(currentUri), UrlMatcher.PathOf(Navigation.ToAbsoluteUri(Href).AbsoluteUri), match);
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        var coincide = ComputeMatch(e.Location);
        if (coincide != _matches)
        {
            _matches = coincide;
            _ = InvokeAsync(StateHasChanged);
        }
    }

    private Task HandleClickAsync(MouseEventArgs args) => Disabled ? Task.CompletedTask : OnClick.InvokeAsync(args);

    /// <inheritdoc />
    public void Dispose()
    {
        _scrollspyLink?.Release();
        if (_subscribed)
        {
            Navigation.LocationChanged -= OnLocationChanged;
        }
    }
}

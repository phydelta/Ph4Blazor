using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Password field with the show or hide button (<c>data-password</c>). It is a <see cref="Ph4InputBase{TValue}"/>: it
/// goes inside an <see cref="EditForm"/> with <c>@bind-Value</c>, like <see cref="InputText"/>, it renders
/// <c>is-invalid</c> if the field has validation errors, and, inside a <see cref="FormField"/>, it takes the
/// <c>id</c>, <c>aria-describedby</c>, and size from it.
/// </summary>
/// <remarks>
/// <para>Additional attributes (<c>id</c>, <c>placeholder</c>, <c>autocomplete</c>, <c>class</c>...) go to the
/// <c>&lt;input&gt;</c>; <c>class</c> is added to the theme's classes. The <c>name</c> attribute is generated as in
/// Blazor's input components (or taken from the additional attributes). It does not support
/// <see cref="FloatingLabel"/> (the button needs a container around the field).</para>
/// <para><b>Render modes.</b> In Static SSR the show button is <b>not rendered</b> (it would never receive the click) and
/// the field is a normal <c>&lt;input type="password"&gt;</c> submitted with the form. In prerendering it is rendered as
/// in interactive and works as soon as there is interactivity. No JS: the field's type is changed by Blazor.</para>
/// <para>Accessibility: the button has a name (<see cref="ToggleLabel"/>), <c>aria-pressed</c>, and
/// <c>aria-controls</c> (if the field has an <c>id</c>); the focus stays on the button.</para>
/// </remarks>
public partial class InputPassword
{
    private bool _visible;

    /// <summary>Icon at the start of the field (for example, a key on sign-in). Without it, there is no icon.</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Whether the show or hide password button is rendered. Default <see langword="true"/>.</summary>
    [Parameter] public bool ShowToggle { get; set; } = true;

    /// <summary>Accessible name of the show button. Without a value, the localized text (<see cref="Ph4TextKeys.AuthShowPassword"/>).</summary>
    [Parameter] public string? ToggleLabel { get; set; }

    /// <summary>Content of the button while the password is hidden. Default: an eye (Feather <c>eye</c>).</summary>
    [Parameter] public RenderFragment? ShowIcon { get; set; } = DefaultShowIcon;

    /// <summary>Content of the button while the password is visible. Default: a crossed-out eye (Feather <c>eye-off</c>).</summary>
    [Parameter] public RenderFragment? HideIcon { get; set; } = DefaultHideIcon;

    /// <summary>
    /// Notified when the password is shown (<see langword="true"/>) or hidden. It is an event, not a link: the state is
    /// read in <see cref="Visible"/>.
    /// </summary>
    [Parameter] public EventCallback<bool> OnVisibilityChanged { get; set; }

    /// <summary>The <c>&lt;input&gt;</c>, to give it focus with <c>FocusAsync()</c>.</summary>
    [DisallowNull] public ElementReference? Element { get; protected set; }

    /// <summary>Whether the password is visible in clear text.</summary>
    public bool Visible => _visible;

    private bool HasToggle => ShowToggle && !IsStaticRendering;

    private string? InputClass => new CssBuilder(ControlClass(StyleProvider.FormInput(CurrentSize)))
        .AddClass(StyleProvider.FormIconInput(), Icon is not null || FormField is { HasIcon: true })
        .AddClass(StyleProvider.PasswordInput(), HasToggle)
        .Build();

    private Task ToggleAsync()
    {
        _visible = !_visible;
        return OnVisibilityChanged.InvokeAsync(_visible);
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, out string? result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        result = value;
        validationErrorMessage = null;
        return true;
    }

    // Feather icons (MIT), like those of ThemeToggle, as inline SVG so as not to depend on Phydelta.Ph4Blazor.Icons.
    private static readonly RenderFragment DefaultShowIcon =
        AuthIcons.Svg("<path d=\"M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z\"></path><circle cx=\"12\" cy=\"12\" r=\"3\"></circle>");

    private static readonly RenderFragment DefaultHideIcon =
        AuthIcons.Svg("<path d=\"M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24\"></path><line x1=\"1\" y1=\"1\" x2=\"23\" y2=\"23\"></line>");
}

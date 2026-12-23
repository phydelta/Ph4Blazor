using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Phydelta.Ph4Blazor.Localization;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of the theme's form controls with <b>their own markup</b> (<see cref="InputPassword"/>,
/// <see cref="InputQuantity{TValue}"/>, <see cref="FormRange{TValue}"/>, and those planned in the following issues:
/// selects with search, date picker, rating, slider...). It is a Blazor <see cref="InputBase{TValue}"/>, so it works
/// with <c>@bind-Value</c> inside an <see cref="EditForm"/> like any <c>Input*</c> (conversion, <c>name</c> in Static
/// SSR, <c>aria-invalid</c>, <see cref="EditContext.NotifyFieldChanged"/>), and adds the theme's parts.
/// </summary>
/// <typeparam name="TValue">Bound value type.</typeparam>
/// <remarks>
/// <para>What it provides to derived classes:</para>
/// <list type="bullet">
///   <item><see cref="StyleProvider"/> and the internal localized texts (<see cref="GetText"/>,
///   <see cref="FormatText"/>, <see cref="Culture"/>, with the culture of a <see cref="Ph4Culture"/>, ADR-007).</item>
///   <item>Integration with <see cref="FormField"/>: <see cref="InputId"/> (the <c>for</c> of the label),
///   <see cref="DescribedBy"/> (help and error), and <see cref="CurrentSize"/>; the control registers its field so that
///   the <see cref="FormField"/> renders its messages.</item>
///   <item>Validation: <see cref="IsInvalid"/> and <see cref="ControlClass"/>, which adds to the theme's classes
///   <c>is-invalid</c>/<c>is-valid</c> (those of the form's <see cref="FieldCssClassProvider"/>, without repeating
///   them), the <c>class</c> from the attributes, and, if the form has Blazor's default provider, installs the
///   <see cref="ThemeFieldCssClassProvider"/>.</item>
///   <item>Render modes: <see cref="IsStaticRendering"/> (so as not to render in Static SSR what would not work without
///   events, such as the button of <see cref="InputPassword"/>).</item>
/// </list>
/// <para>As in Blazor's <c>Input*</c> components, <c>class</c>, <c>style</c>, and the rest of the attributes go in
/// <see cref="InputBase{TValue}.AdditionalAttributes"/>: put <c>@attributes="AdditionalAttributes"</c> on the control
/// and then <c>class="@ControlClass(...)"</c>. See <c>docs/forms.md</c>.</para>
/// </remarks>
public abstract class Ph4InputBase<TValue> : InputBase<TValue>
{
    /// <summary>Theme class provider.</summary>
    [Inject] protected IStyleProvider StyleProvider { get; set; } = default!;

    // Internal texts (ADR-007): optional in DI, as in Ph4ComponentBase.
    [Inject] private IServiceProvider Services { get; set; } = default!;

    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? CascadedCulture { get; set; }

    /// <summary>The <see cref="FormField"/> (or <see cref="FloatingLabel"/>) containing the control, if there is one.</summary>
    [CascadingParameter] protected FormFieldContext? FormField { get; set; }

    /// <summary>The <see cref="Phydelta.Ph4Blazor.InputGroup"/> containing the control, if there is one.</summary>
    [CascadingParameter] protected InputGroup? InputGroup { get; set; }

    // Wizard (#24): the step that contains the control validates its field when moving forward.
    [CascadingParameter] private WizardStep? WizardStep { get; set; }

    /// <summary>Size of the control. Without it, that of the <see cref="FormField"/> containing it (inside an <see cref="InputGroup"/>, none: the group sets it).</summary>
    [Parameter] public Size? Size { get; set; }

    /// <summary>
    /// Disables the control. The <c>disabled</c> attribute sets it too (component parameter names are
    /// case-insensitive), so <c>Disabled="true"</c> and <c>disabled</c> are the same.
    /// </summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>
    /// Read-only: the value can be selected and copied but not changed. The <c>readonly</c> attribute sets it too. As
    /// in HTML, it has no effect on controls without text (checkbox, radio, range, native select).
    /// </summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Internal texts (the <see cref="IPh4Texts"/> from DI or <see cref="Ph4Texts.Default"/>).</summary>
    protected IPh4Texts Texts => Services.GetService<IPh4Texts>() ?? Ph4Texts.Default;

    /// <summary>Culture of the formats: that of a <see cref="Ph4Culture"/> or <see cref="CultureInfo.CurrentCulture"/>.</summary>
    protected CultureInfo Culture => CascadedCulture ?? CultureInfo.CurrentCulture;

    /// <summary>Internal text of <paramref name="key"/> (<see cref="Ph4TextKeys"/>) in the component's culture.</summary>
    protected string GetText(string key) => CascadedCulture is null ? Texts.Get(key) : Texts.Get(key, CascadedCulture);

    /// <summary>Internal text with composite formatting, filled in with <see cref="Culture"/>.</summary>
    protected string FormatText(string key, params object?[] args) => string.Format(Culture, GetText(key), args);

    /// <summary>
    /// Text with composite formatting, filled in with <see cref="Culture"/>: <paramref name="format"/> (the component's text
    /// parameter) or, without it, the internal text of <paramref name="key"/>.
    /// </summary>
    private protected string FormatTextOr(string? format, string key, params object?[] args) =>
        string.Format(Culture, format ?? GetText(key), args);

    /// <summary>
    /// <see langword="true"/> in Static SSR (with no interactive mode assigned and no interactive renderer): events will
    /// never be raised. Same criterion as <see cref="Ph4ComponentBase"/> (ADR-002).
    /// </summary>
    protected bool IsStaticRendering => AssignedRenderMode is null && !RendererInfo.IsInteractive;

    /// <summary>Whether the control is disabled (<see cref="Disabled"/>, also set by the <c>disabled</c> attribute).</summary>
    protected bool IsDisabled => Disabled;

    /// <summary>Whether the control is read-only (<see cref="ReadOnly"/>, also set by the <c>readonly</c> attribute).</summary>
    protected bool IsReadOnly => ReadOnly;

    /// <summary>Whether the field has validation errors.</summary>
    protected bool IsInvalid => EditContext is not null && !EditContext.IsValid(FieldIdentifier);

    /// <summary>
    /// <c>id</c> of the control: that of the attributes or the one the <see cref="FormField"/>'s label expects.
    /// </summary>
    protected string? InputId => AdditionalAttributes is not null && AdditionalAttributes.TryGetValue("id", out var id)
        && Convert.ToString(id, CultureInfo.InvariantCulture) is { Length: > 0 } texto
            ? texto
            : FormField?.InputId;

    /// <summary>
    /// <c>aria-describedby</c> of the control: that of the attributes plus the help and error of the <see cref="FormField"/>.
    /// </summary>
    protected string? DescribedBy => FormFieldContext.Join(
        AdditionalAttributes is not null && AdditionalAttributes.TryGetValue("aria-describedby", out var valor)
            ? Convert.ToString(valor, CultureInfo.InvariantCulture)
            : null,
        FormField?.DescribedBy);

    /// <summary>Size in use: none inside an <see cref="InputGroup"/>; otherwise <see cref="Size"/> or the field's.</summary>
    protected Size CurrentSize => InputGroup is not null ? Phydelta.Ph4Blazor.Size.Medium : Size ?? FormField?.Size ?? Phydelta.Ph4Blazor.Size.Medium;

    /// <summary>
    /// Classes of the control: <paramref name="themeClasses"/> (from the <see cref="IStyleProvider"/>), <c>is-invalid</c> if
    /// there are errors, and <see cref="InputBase{TValue}.CssClass"/> (the <c>class</c> from the attributes and the one from
    /// the <see cref="FieldCssClassProvider"/>), without repeats.
    /// </summary>
    protected string? ControlClass(string? themeClasses) => new CssBuilder(themeClasses)
        .AddClass(StyleProvider.FieldValidation(valid: false), IsInvalid)
        .AddClass(CssClass)
        .Build();

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (EditContext is not null)
        {
            ThemeFieldCssClassProvider.EnsureInstalled(EditContext, StyleProvider);
            FormField?.SetField(FieldIdentifier);
            WizardStep?.RegisterField(FieldIdentifier);
        }
    }
}

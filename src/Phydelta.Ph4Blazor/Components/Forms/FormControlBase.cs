using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Base of the theme controls that <b>wrap</b> a Blazor <c>Input*</c> without reimplementing it
/// (<see cref="FormInput"/> over <see cref="InputText"/>, <see cref="FormSelect{TValue}"/> over
/// <see cref="InputSelect{TValue}"/>, etc.): it receives <c>@bind-Value</c> (<see cref="Value"/>,
/// <see cref="ValueChanged"/>, and <see cref="ValueExpression"/>) and passes it as is to the Blazor control, which
/// still does the binding, the conversion, Static SSR's <c>name</c> attribute, <c>aria-invalid</c>, and the
/// notification to the <see cref="EditContext"/>. The base adds the theme's parts: the classes from
/// <see cref="IStyleProvider"/>, the <c>id</c> and <c>aria-describedby</c> of the containing <see cref="FormField"/>,
/// the size, and the <see cref="ThemeFieldCssClassProvider"/>.
/// </summary>
/// <typeparam name="TValue">Type of the bound value.</typeparam>
/// <remarks>
/// <para>For a control with its own markup (one that does not wrap any <c>Input*</c>), inherit from
/// <see cref="Ph4InputBase{TValue}"/>. See <c>docs/forms.md</c>.</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> (<c>placeholder</c>, <c>disabled</c>, <c>autocomplete</c>...)
/// go to the control. The validation class (<c>is-invalid</c>/<c>is-valid</c>) is added by the Blazor control with the
/// form's <see cref="FieldCssClassProvider"/>; if the form has its own, the base adds <c>is-invalid</c> when there are
/// errors.</para>
/// </remarks>
public abstract class FormControlBase<TValue> : Ph4ComponentBase, IDisposable
{
    private EditContext? _subscribedContext;
    private Expression<Func<TValue>>? _previousExpression;
    private bool _themeProviderInstalled;

    /// <summary>Value of the control. Use <c>@bind-Value</c>.</summary>
    [Parameter] public TValue? Value { get; set; }

    /// <summary>Called when the value changes.</summary>
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }

    /// <summary>Expression of the bound value (set by <c>@bind-Value</c>): identifies the field for validation.</summary>
    [Parameter] public Expression<Func<TValue>>? ValueExpression { get; set; }

    /// <summary>Name of the field in conversion messages (like <see cref="InputBase{TValue}.DisplayName"/>).</summary>
    [Parameter] public string? DisplayName { get; set; }

    /// <summary>Size of the control. Without it, that of the containing <see cref="FormField"/> (inside an <see cref="InputGroup"/>, none: the group sets it).</summary>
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

    /// <summary>The form's <see cref="EditContext"/>, or <see langword="null"/> outside an <see cref="EditForm"/>.</summary>
    [CascadingParameter] protected EditContext? EditContext { get; set; }

    /// <summary>The <see cref="FormField"/> (or <see cref="FloatingLabel"/>) containing the control, if there is one.</summary>
    [CascadingParameter] protected FormFieldContext? FormField { get; set; }

    /// <summary>The <see cref="Phydelta.Ph4Blazor.InputGroup"/> containing the control, if there is one.</summary>
    [CascadingParameter] protected InputGroup? InputGroup { get; set; }

    // Wizard (#24): the step that contains the control validates its field when moving forward.
    [CascadingParameter] private WizardStep? WizardStep { get; set; }

    /// <summary>The field of <see cref="ValueExpression"/>, or <see langword="null"/> if it was not given.</summary>
    protected FieldIdentifier? FieldIdentifier { get; private set; }

    /// <summary>Whether the control is disabled (<see cref="Disabled"/>, also set by the <c>disabled</c> attribute).</summary>
    protected bool IsDisabled => Disabled;

    /// <summary>Whether the control is read-only (<see cref="ReadOnly"/>, also set by the <c>readonly</c> attribute).</summary>
    protected bool IsReadOnly => ReadOnly;

    /// <summary>Whether the field has validation errors.</summary>
    protected bool IsInvalid => EditContext is not null && FieldIdentifier is { } campo && !EditContext.IsValid(campo);

    /// <summary><c>id</c> of the control: <see cref="Ph4ComponentBase.Id"/> or the one the <see cref="FormField"/>'s label expects.</summary>
    protected virtual string? ControlId => Id ?? FormField?.InputId;

    /// <summary>
    /// <c>aria-describedby</c> of the control: that of <see cref="Ph4ComponentBase.AdditionalAttributes"/> plus the help
    /// and the error of the <see cref="FormField"/>.
    /// </summary>
    protected string? DescribedBy =>
        FormFieldContext.Join(GetAdditionalAttribute("aria-describedby") as string, FormField?.DescribedBy);

    /// <summary>Size in use: none inside an <see cref="InputGroup"/>; otherwise <see cref="Size"/> or the field's.</summary>
    protected Size CurrentSize => InputGroup is not null ? Phydelta.Ph4Blazor.Size.Medium : Size ?? FormField?.Size ?? Phydelta.Ph4Blazor.Size.Medium;

    /// <summary>
    /// <c>placeholder</c> of the control: that of the attributes or, with a floating label, the label's text (Bootstrap
    /// needs one to know whether the control is empty).
    /// </summary>
    protected string? EffectivePlaceholder =>
        GetAdditionalAttribute("placeholder") as string
        ?? (FormField is { Floating: true } campo ? (string.IsNullOrEmpty(campo.Label) ? " " : campo.Label) : null);

    /// <summary>
    /// Classes of the control: <paramref name="themeClasses"/> (from <see cref="IStyleProvider"/>), <c>form-icon-input</c>
    /// if the field has an icon, <c>is-invalid</c> if needed (see the class remarks), and
    /// <see cref="Ph4ComponentBase.Class"/>.
    /// </summary>
    protected string? ControlClass(string? themeClasses) => CombineClass(new CssBuilder(themeClasses)
        .AddClass(StyleProvider.FormIconInput(), FormField is { HasIcon: true })
        .AddClass(FallbackValidationClass));

    /// <summary>
    /// <c>is-invalid</c> if the field has errors and the form does not use the <see cref="ThemeFieldCssClassProvider"/>
    /// (with it, the class is set by the Blazor control); otherwise, <see langword="null"/>.
    /// </summary>
    protected string? FallbackValidationClass =>
        IsInvalid && !_themeProviderInstalled ? StyleProvider.FieldValidation(valid: false) : null;

    /// <summary>Validation messages of the field (empty outside an <see cref="EditForm"/> or without a <see cref="ValueExpression"/>).</summary>
    protected IReadOnlyList<string> ValidationMessages =>
        EditContext is not null && FieldIdentifier is { } campo ? [.. EditContext.GetValidationMessages(campo)] : [];

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!ReferenceEquals(ValueExpression, _previousExpression))
        {
            _previousExpression = ValueExpression;
            FieldIdentifier = ValueExpression is null ? null : Microsoft.AspNetCore.Components.Forms.FieldIdentifier.Create(ValueExpression);
        }

        if (!ReferenceEquals(_subscribedContext, EditContext))
        {
            Unsubscribe();
            _subscribedContext = EditContext;
            if (_subscribedContext is not null)
            {
                _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
            }
        }

        _themeProviderInstalled = EditContext is not null
            && ThemeFieldCssClassProvider.EnsureInstalled(EditContext, StyleProvider) is not null;

        if (FieldIdentifier is { } campo)
        {
            FormField?.SetField(campo);
            WizardStep?.RegisterField(campo);
        }
    }

    // aria-describedby changes with the errors: Blazor control repaints itself, and so does this one.
    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e) => StateHasChanged();

    private void Unsubscribe()
    {
        if (_subscribedContext is not null)
        {
            _subscribedContext.OnValidationStateChanged -= OnValidationStateChanged;
        }
    }

    /// <summary>Stops listening for the form's validation changes.</summary>
    /// <param name="disposing">Whether it is called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Unsubscribe();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

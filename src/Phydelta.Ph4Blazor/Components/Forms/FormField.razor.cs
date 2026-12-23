using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Complete form field: label, control, help text, and validation messages with the theme's classes
/// (<c>mb-3</c> › <c>form-label</c> + control + <c>form-text</c> + <c>invalid-feedback</c>). Also horizontal
/// (<see cref="Horizontal"/>: a <c>row</c> with <c>col-form-label</c>), as a group of checkboxes or radios
/// (<see cref="Group"/>: <c>&lt;fieldset&gt;</c> and <c>&lt;legend&gt;</c>), with a floating label
/// (<see cref="FloatingLabel"/>), and with an icon at the start (<see cref="Icon"/>).
/// </summary>
/// <example>
/// <code>
/// &lt;FormField Label="Email" Help="We will not share it with anyone."&gt;
///   &lt;FormInput Type="email" @bind-Value="model.Email" /&gt;
/// &lt;/FormField&gt;
///
/// @* With a Blazor Input*: the application sets the id and the classes. *@
/// &lt;FormField Label="City" InputId="city" For="() =&gt; model.City"&gt;
///   &lt;InputText id="city" class="form-control" @bind-Value="model.City" /&gt;
/// &lt;/FormField&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>It passes a <see cref="FormFieldContext"/> in cascade: the theme's controls (<see cref="FormInput"/>,
/// <see cref="FormSelect{TValue}"/>, <see cref="InputPassword"/>...) take their <c>id</c> (the <c>for</c> of the
/// label), <c>aria-describedby</c> (help and error), and size from it, and return their field so that the validation
/// message appears without <see cref="For"/>. With a loose Blazor <c>Input*</c>, set its <c>id</c> in
/// <see cref="InputId"/> and the field in <see cref="For"/>.</para>
/// <para>The error message (<c>{InputId}-error</c>) only exists while there are errors, and then the control links to
/// it with <c>aria-describedby</c>; the control has <c>aria-invalid</c> (set by Blazor) and <c>is-invalid</c> (set by
/// <see cref="ThemeFieldCssClassProvider"/>, which the field installs if the form has Blazor's default provider).</para>
/// <para><see cref="Ph4ComponentBase.Id"/>, <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/>, and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the container
/// (the <c>&lt;div&gt;</c> or the <c>&lt;fieldset&gt;</c>); in a grid (<c>row g-3</c>), put the column in <c>Class</c>
/// and set <see cref="BottomMargin"/> to <see langword="false"/>.</para>
/// <para><b>Render modes.</b> Markup only: the same in Static SSR (the messages appear in the response to the form's
/// POST), in prerendering, and with interactivity (they update on validation).</para>
/// </remarks>
public partial class FormField
{
    private readonly string _generatedId = ElementIds.Next("field");
    private readonly FormFieldContext _context;
    private EditContext? _subscribedContext;
    private FieldIdentifier? _forField;
    private Expression<Func<object?>>? _previousFor;

    /// <summary>Creates the field.</summary>
    public FormField()
    {
        _context = new FormFieldContext(_generatedId, () => _ = InvokeAsync(StateHasChanged), () => Messages.Count > 0);
    }

    /// <summary>The field's control (a theme control or a Blazor <c>Input*</c>) or, in a group, its checkboxes.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Label text.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Label content with markup (takes priority over <see cref="Label"/>).</summary>
    [Parameter] public RenderFragment? LabelContent { get; set; }

    /// <summary>Help text below the control (<c>form-text</c>), linked with <c>aria-describedby</c>.</summary>
    [Parameter] public string? Help { get; set; }

    /// <summary>Help text with markup (takes priority over <see cref="Help"/>).</summary>
    [Parameter] public RenderFragment? HelpContent { get; set; }

    /// <summary>
    /// Message when the field is valid ("Looks good!" (es: "¡Bien!"), <c>valid-feedback</c>). It only appears if the form
    /// marks valid fields (<see cref="FieldValidationClasses.ShowValid"/>) and the field has been changed or validated.
    /// </summary>
    [Parameter] public string? ValidText { get; set; }

    /// <summary>
    /// Messages as a tooltip over the next field (<c>invalid-tooltip</c>/<c>valid-tooltip</c>, like the "Tooltips" example
    /// in <c>forms/validation</c>) instead of text below the control.
    /// </summary>
    [Parameter] public bool FeedbackTooltip { get; set; }

    /// <summary>
    /// Field whose messages are shown. Without it, that of the theme control it contains (which registers itself).
    /// </summary>
    [Parameter] public Expression<Func<object?>>? For { get; set; }

    /// <summary>
    /// <c>id</c> of the control (the <c>for</c> of the label). Without it, a generated one that the theme's controls take
    /// by themselves.
    /// </summary>
    [Parameter] public string? InputId { get; set; }

    /// <summary>Size of the field: that of the controls (if they have none of their own) and, in horizontal, that of the label.</summary>
    [Parameter] public Size Size { get; set; }

    /// <summary>Label beside the control (<c>row</c> + <c>col-form-label</c>) instead of above it.</summary>
    [Parameter] public bool Horizontal { get; set; }

    /// <summary>Label columns in horizontal layout (from 1 to 11; the control takes the rest). Default 2.</summary>
    [Parameter] public int LabelColumns { get; set; } = 2;

    /// <summary>Breakpoint from which the horizontal field puts the label beside. Default <c>sm</c>.</summary>
    [Parameter] public Breakpoint Breakpoint { get; set; } = Breakpoint.Small;

    /// <summary>
    /// Group of checkboxes or radios: <c>&lt;fieldset&gt;</c> with the label in a <c>&lt;legend&gt;</c> (without <c>for</c>).
    /// Each checkbox has its own label.
    /// </summary>
    [Parameter] public bool Group { get; set; }

    /// <summary>Icon at the start of the control (<c>form-icon-container</c>, a Ph4Blazor extension).</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Bottom margin (<c>mb-3</c>). Default <see langword="true"/>; remove it in a grid with <c>g-*</c>.</summary>
    [Parameter] public bool BottomMargin { get; set; } = true;

    /// <summary>Whether the label is floating (set by <see cref="FloatingLabel"/>).</summary>
    protected virtual bool IsFloating => false;

    private bool HasLabel => LabelContent is not null || !string.IsNullOrEmpty(Label);

    private Size CurrentSize => Size;

    [CascadingParameter] private EditContext? CascadedEditContext { get; set; }

    // Wizard (#24): the For field is validated with the step that contains it.
    [CascadingParameter] private WizardStep? WizardStep { get; set; }

    private string? RootClass => CombineClass(new CssBuilder(StyleProvider.FormField(Horizontal, BottomMargin))
        .AddClass(StyleProvider.FormFieldTooltip(), FeedbackTooltip));

    private string? FieldsetDescribedBy => _context.DescribedBy;

    // Field for the messages: For, or the one registered by the control.
    private FieldIdentifier? CurrentField => _forField ?? _context.Field;

    private IReadOnlyList<string> Messages =>
        CascadedEditContext is not null && CurrentField is { } campo
            ? [.. CascadedEditContext.GetValidationMessages(campo)]
            : [];

    private bool IsValidShown =>
        CascadedEditContext is not null && CurrentField is { } campo
        && ThemeFieldCssClassProvider.GetInstalled(CascadedEditContext) is { } proveedor
        && proveedor.IsValidShown(CascadedEditContext, campo);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _context.InputId = InputId ?? _generatedId;
        _context.HelpId = HelpContent is not null || !string.IsNullOrEmpty(Help) ? $"{_context.InputId}-help" : null;
        _context.Label = Label;
        _context.Size = Size;
        _context.Floating = IsFloating;
        _context.HasIcon = Icon is not null;

        if (!ReferenceEquals(For, _previousFor))
        {
            _previousFor = For;
            _forField = For is null ? null : FieldIdentifier.Create(For);
        }

        if (_forField is { } campo)
        {
            WizardStep?.RegisterField(campo);
        }

        if (!ReferenceEquals(_subscribedContext, CascadedEditContext))
        {
            Unsubscribe();
            _subscribedContext = CascadedEditContext;
            if (_subscribedContext is not null)
            {
                ThemeFieldCssClassProvider.EnsureInstalled(_subscribedContext, StyleProvider);
                _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
            }
        }
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e) => StateHasChanged();

    private void Unsubscribe()
    {
        if (_subscribedContext is not null)
        {
            _subscribedContext.OnValidationStateChanged -= OnValidationStateChanged;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Unsubscribe();
        GC.SuppressFinalize(this);
    }
}

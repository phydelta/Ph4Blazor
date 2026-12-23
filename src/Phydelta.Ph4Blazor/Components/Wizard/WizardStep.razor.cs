using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Step of a <see cref="Wizard"/>: a panel (<c>tab-pane</c>) with the step's fields; its <see cref="Title"/> and
/// <see cref="Icon"/> are shown in the progress indicator.
/// </summary>
/// <remarks>
/// <para>It has to be inside a <see cref="Wizard"/>. The order of the steps is that of the components.</para>
/// <para><b>Step fields.</b> When moving forward only the step's fields are validated: those of the theme's controls it
/// contains (<see cref="FormControlBase{TValue}"/>, <see cref="Ph4InputBase{TValue}"/> and <see cref="FormField.For"/>),
/// which register themselves, and the names in <see cref="Fields"/> (properties of the wizard's model), for
/// Blazor's <c>Input*</c> or other controls. A step without known fields does not block.</para>
/// <para>The panel (<c>role="group"</c>) is named by the step's button in the indicator and receives focus when reached with
/// interactivity (<c>tabindex="-1"</c>). All panels are in the form; the inactive ones are hidden by the theme
/// (so their fields are also submitted in Static SSR). <see cref="Ph4ComponentBase.Id"/> is the <c>id</c> of the panel
/// (if not given it is generated; the button uses <c>{id}-step</c>), and <see cref="Ph4ComponentBase.Class"/>,
/// <see cref="Ph4ComponentBase.Style"/> and <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the panel.</para>
/// </remarks>
public partial class WizardStep
{
    private readonly HashSet<FieldIdentifier> _registeredFields = [];
    private string? _generatedId;
    private ElementReference _element;

    [CascadingParameter] private Wizard? Parent { get; set; }

    /// <summary>Content of the step (fields, text…).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Title of the step in the indicator and in its accessible name.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Icon of the step's circle in the indicator. Without it, the step number.</summary>
    [Parameter] public RenderFragment? Icon { get; set; }

    /// <summary>Optional step: shows "Skip" (moves to the next one without validating) and "Optional" (es: "Opcional") under the title.</summary>
    [Parameter] public bool Optional { get; set; }

    /// <summary>
    /// Final confirmation step (<i>Done</i>): it is only reached when finishing (after <see cref="Wizard.OnFinish"/>);
    /// it is shown without footer and the previous ones can no longer be returned to. It goes last.
    /// </summary>
    [Parameter] public bool Final { get; set; }

    /// <summary>
    /// Names of the wizard model's properties that are validated in this step, in addition to those of the theme's controls
    /// (which register themselves). Useful with Blazor's <c>Input*</c>: <c>Fields="@(["Telefono", "Direccion"])"</c>.
    /// </summary>
    [Parameter] public IEnumerable<string>? Fields { get; set; }

    /// <summary>Index (from 0) of the step in the wizard, or -1 if it is not registered.</summary>
    public int Index => Parent?.IndexOf(this) ?? -1;

    /// <summary>Whether it is the current step.</summary>
    public bool IsActive => Parent?.IsActive(this) == true;

    /// <summary>Whether the step has been skipped (optional ones only).</summary>
    public bool IsSkipped => Parent?.IsSkipped(this) == true;

    internal string PaneId => Id ?? (_generatedId ??= ElementIds.Next("wizard-step"));

    internal string ButtonId => $"{PaneId}-step";

    private string? PaneClasses => CombineClass(new CssBuilder(StyleProvider.TabPane()).AddClass("active", IsActive));

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(WizardStep)} must be inside a {nameof(Wizard)}.");
        }

        Parent.Register(this);
    }

    /// <summary>
    /// Registers a field of the step (done by the theme controls it contains) so it is validated when moving forward. Registering the
    /// same field again does nothing.
    /// </summary>
    internal void RegisterField(FieldIdentifier field) => _registeredFields.Add(field);

    // Registered fields and those of Fields (on the EditContext model), without repeating.
    internal IReadOnlyList<FieldIdentifier> GetFields(EditContext editContext)
    {
        var campos = new List<FieldIdentifier>(_registeredFields);
        if (Fields is not null)
        {
            foreach (var nombre in Fields)
            {
                var campo = new FieldIdentifier(editContext.Model, nombre);
                if (!campos.Contains(campo))
                {
                    campos.Add(campo);
                }
            }
        }

        return campos;
    }

    internal ValueTask FocusAsync() => _element.FocusAsync();

    internal void Refresh() => StateHasChanged();

    /// <inheritdoc />
    public void Dispose()
    {
        Parent?.Unregister(this);
        GC.SuppressFinalize(this);
    }
}

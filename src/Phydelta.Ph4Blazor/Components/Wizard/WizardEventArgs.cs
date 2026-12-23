using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>How another step of a <see cref="Wizard"/> is reached.</summary>
public enum WizardNavigation
{
    /// <summary>"Next" button (or Enter in a field): the current step has been validated.</summary>
    Next,

    /// <summary>"Previous" button: without validating.</summary>
    Previous,

    /// <summary>"Skip" button of an optional step: without validating.</summary>
    Skip,

    /// <summary>Click on a step of the progress indicator (or <see cref="Wizard.GoToAsync"/>).</summary>
    Jump,
}

/// <summary>
/// Data of <see cref="Wizard.OnStepChanging"/>: the current step, the target one and the reason. Set <see cref="Cancel"/> to
/// <see langword="true"/> to stay on the current step.
/// </summary>
public sealed class WizardStepChangingEventArgs
{
    /// <summary>Creates the event data.</summary>
    /// <param name="currentStep">Index (from 0) of the current step.</param>
    /// <param name="newStep">Index of the target step.</param>
    /// <param name="navigation">How the step is changed.</param>
    /// <param name="editContext">The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> of the wizard.</param>
    public WizardStepChangingEventArgs(int currentStep, int newStep, WizardNavigation navigation, EditContext editContext)
    {
        CurrentStep = currentStep;
        NewStep = newStep;
        Navigation = navigation;
        EditContext = editContext;
    }

    /// <summary>Index (from 0) of the current step.</summary>
    public int CurrentStep { get; }

    /// <summary>Index (from 0) of the step being moved to.</summary>
    public int NewStep { get; }

    /// <summary>How the step is changed.</summary>
    public WizardNavigation Navigation { get; }

    /// <summary>
    /// The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> of the wizard (for custom checks or to add
    /// messages with a <see cref="ValidationMessageStore"/>).
    /// </summary>
    public EditContext EditContext { get; }

    /// <summary>Cancels the step change.</summary>
    public bool Cancel { get; set; }
}

/// <summary>
/// Data of <see cref="Wizard.OnFinish"/>: the whole form, already validated. Set <see cref="Cancel"/> to
/// <see langword="true"/> if it cannot be finished (e.g. the server rejects the data): the wizard stays on the
/// last step.
/// </summary>
public sealed class WizardFinishEventArgs
{
    /// <summary>Creates the event data.</summary>
    /// <param name="editContext">The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> of the wizard.</param>
    public WizardFinishEventArgs(EditContext editContext) => EditContext = editContext;

    /// <summary>The <see cref="Microsoft.AspNetCore.Components.Forms.EditContext"/> of the wizard (its <c>Model</c> holds the data).</summary>
    public EditContext EditContext { get; }

    /// <summary>Prevents finishing: it does not go to the final step.</summary>
    public bool Cancel { get; set; }
}

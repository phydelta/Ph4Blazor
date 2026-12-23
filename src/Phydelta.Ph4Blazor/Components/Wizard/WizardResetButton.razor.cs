using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// "Start over" (es: "Volver a empezar") button of a <see cref="Wizard"/> (<i>Start Over</i>, on the final step): it goes back to the first
/// step with <see cref="Wizard.ResetAsync"/>, which raises <see cref="Wizard.OnReset"/> so the page clears the model.
/// </summary>
/// <remarks>
/// <para>It has to be inside a <see cref="Wizard"/> (usually in the <see cref="WizardStep.Final"/> step).</para>
/// <para><b>Render modes.</b> With interactivity it is a normal button. In <b>Static SSR</b> it is a submit button with the
/// <c>reset</c> action (it works if the wizard has <see cref="Wizard.FormName"/>; otherwise it comes out disabled).</para>
/// <para><see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/> and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the button.</para>
/// </remarks>
public partial class WizardResetButton
{
    [CascadingParameter] private Wizard? Parent { get; set; }

    /// <summary>Button text. Without it, the localized one (<see cref="Localization.Ph4TextKeys.WizardStartOver"/>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Button variant (default <see cref="ButtonVariant.Solid"/>).</summary>
    [Parameter] public ButtonVariant Variant { get; set; }

    /// <summary>Button color (default <see cref="Color.Primary"/>).</summary>
    [Parameter] public Color Color { get; set; } = Color.Primary;

    /// <summary>Button size.</summary>
    [Parameter] public Size Size { get; set; }

    private bool Submits => IsStaticRendering;

    private bool IsDisabled => IsStaticRendering && Parent?.FormName is null;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(WizardResetButton)} must be inside a {nameof(Wizard)}.");
        }
    }

    private Task OnClickAsync() => Submits ? Task.CompletedTask : Parent!.ResetAsync();
}

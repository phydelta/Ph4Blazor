using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Installs in the <see cref="EditContext"/> of the containing <see cref="EditForm"/> the theme's
/// <see cref="ThemeFieldCssClassProvider"/>, so that all its <c>Input*</c> components (including loose Blazor ones)
/// get <c>is-invalid</c> and, with <see cref="ShowValid"/>, <c>is-valid</c>. It renders nothing.
/// </summary>
/// <example>
/// <code>
/// &lt;EditForm Model="model" OnValidSubmit="Save"&gt;
///   &lt;DataAnnotationsValidator /&gt;
///   &lt;FieldValidationClasses ShowValid="true" /&gt;
///   &lt;InputText @bind-Value="model.Name" class="form-control" /&gt;   @* form-control is-valid / is-invalid *@
/// &lt;/EditForm&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The theme's form components already install it on their own if the <see cref="EditContext"/> has Blazor's
/// default provider; this component is for marking valid fields, for Blazor's <c>Input*</c> components without any
/// theme component, or for installing a custom provider (<see cref="Provider"/>) that the components respect.</para>
/// <para>It works in all render modes, including Static SSR (the classes appear in the HTML of the response to the
/// POST).</para>
/// </remarks>
public sealed class FieldValidationClasses : ComponentBase
{
    private EditContext? _installedOn;
    private bool _installedShowValid;
    private FieldCssClassProvider? _installedProvider;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    [Inject] private IStyleProvider StyleProvider { get; set; } = default!;

    /// <summary>
    /// Whether fields without errors get <c>is-valid</c> once modified or when the form is validated (like Bootstrap's
    /// <c>was-validated</c>). Default <see langword="false"/>.
    /// </summary>
    [Parameter] public bool ShowValid { get; set; }

    /// <summary>Custom provider instead of the theme's. The form components do not replace it.</summary>
    [Parameter] public FieldCssClassProvider? Provider { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException(
                $"{nameof(FieldValidationClasses)} requires a cascading {nameof(EditContext)}: put it inside an {nameof(EditForm)}.");
        }

        if (ReferenceEquals(_installedOn, CurrentEditContext) && _installedShowValid == ShowValid
            && ReferenceEquals(_installedProvider, Provider))
        {
            return;
        }

        if (Provider is not null)
        {
            ThemeFieldCssClassProvider.InstallCustom(CurrentEditContext, Provider);
        }
        else
        {
            ThemeFieldCssClassProvider.Install(CurrentEditContext, StyleProvider, ShowValid);
        }

        _installedOn = CurrentEditContext;
        _installedShowValid = ShowValid;
        _installedProvider = Provider;
    }
}

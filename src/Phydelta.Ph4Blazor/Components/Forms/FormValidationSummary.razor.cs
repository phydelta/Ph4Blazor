using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Summary of the form's validation errors in a theme <see cref="Alert"/> (Blazor's <see cref="ValidationSummary"/>
/// with style): a list with all the messages, or only those of <see cref="Model"/>. It renders nothing while there are
/// no errors.
/// </summary>
/// <example>
/// <code>
/// &lt;EditForm Model="model" OnValidSubmit="Save"&gt;
///   &lt;DataAnnotationsValidator /&gt;
///   &lt;FormValidationSummary Title="Check the form" /&gt;
///   …
/// &lt;/EditForm&gt;
/// </code>
/// </example>
/// <remarks>
/// <para>The alert has <c>role="alert"</c>: screen readers announce it when it appears. <see cref="Ph4ComponentBase.Id"/>,
/// <see cref="Ph4ComponentBase.Class"/>, <see cref="Ph4ComponentBase.Style"/>, and
/// <see cref="Ph4ComponentBase.AdditionalAttributes"/> go to the alert.</para>
/// <para><b>Render modes.</b> The same in all; in Static SSR it appears in the response to the form's POST.</para>
/// </remarks>
public partial class FormValidationSummary
{
    private EditContext? _subscribedContext;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    /// <summary>Only the messages of this object (the model or a nested object). Without it, all of the form's.</summary>
    [Parameter] public object? Model { get; set; }

    /// <summary>Title above the list (for example, "Check the form"). Without it, just the list.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Heading level (<c>h1</c>...<c>h6</c>). Default 4, as in <see cref="Alert"/>.</summary>
    [Parameter] public int HeadingLevel { get; set; } = 4;

    /// <summary>Variant of the alert. Default: the soft one.</summary>
    [Parameter] public AlertVariant Variant { get; set; }

    /// <summary>Color of the alert. Default <see cref="Color.Danger"/>.</summary>
    [Parameter] public Color Color { get; set; } = Color.Danger;

    private IReadOnlyList<string> Messages
    {
        get
        {
            if (_subscribedContext is null)
            {
                return [];
            }

            return Model is null
                ? [.. _subscribedContext.GetValidationMessages().Distinct(StringComparer.Ordinal)]
                : [.. _subscribedContext.GetValidationMessages(new FieldIdentifier(Model, string.Empty)).Distinct(StringComparer.Ordinal)];
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException(
                $"{nameof(FormValidationSummary)} requires a cascading {nameof(EditContext)}: put it inside an {nameof(EditForm)}.");
        }

        if (!ReferenceEquals(CurrentEditContext, _subscribedContext))
        {
            Unsubscribe();
            _subscribedContext = CurrentEditContext;
            _subscribedContext.OnValidationStateChanged += OnValidationStateChanged;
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

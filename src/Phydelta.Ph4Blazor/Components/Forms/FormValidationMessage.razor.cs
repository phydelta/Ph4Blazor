using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Validation messages of a field with the theme's style (<c>invalid-feedback</c>, or <c>invalid-tooltip</c> with
/// <see cref="Tooltip"/>): the Blazor <see cref="ValidationMessage{TValue}"/> in a single element, to link it with
/// <c>aria-describedby</c> from the control. It renders nothing while the field has no errors.
/// </summary>
/// <typeparam name="TValue">Field type.</typeparam>
/// <example>
/// <code>
/// &lt;InputText id="city" class="form-control" @bind-Value="model.City" aria-describedby="city-error" /&gt;
/// &lt;FormValidationMessage Id="city-error" For="() =&gt; model.City" /&gt;
/// </code>
/// </example>
/// <remarks>
/// <para><see cref="FormField"/> already renders the messages of its control: this component is for fields without a
/// <see cref="FormField"/> (inside an <see cref="InputGroup"/> with <see cref="InputGroup.HasValidation"/>, in a
/// table...). Several messages for the same field are separated by a line break.</para>
/// <para><b>Render modes.</b> The same in all; in Static SSR the messages appear in the response to the POST.</para>
/// </remarks>
public partial class FormValidationMessage<TValue>
{
    private EditContext? _subscribedContext;
    private Expression<Func<TValue>>? _previousFor;
    private FieldIdentifier _field;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    /// <summary>Field whose messages are shown.</summary>
    [Parameter, EditorRequired] public Expression<Func<TValue>>? For { get; set; }

    /// <summary>As a tooltip over the next field (<c>invalid-tooltip</c>; the container needs <c>position-relative</c>).</summary>
    [Parameter] public bool Tooltip { get; set; }

    private IReadOnlyList<string> Messages =>
        _subscribedContext is null ? [] : [.. _subscribedContext.GetValidationMessages(_field)];

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException(
                $"{GetType().Name} requires a cascading {nameof(EditContext)}: put it inside an {nameof(EditForm)}.");
        }

        if (For is null)
        {
            throw new InvalidOperationException($"{GetType().Name} requires the {nameof(For)} parameter.");
        }

        if (!ReferenceEquals(For, _previousFor))
        {
            _field = FieldIdentifier.Create(For);
            _previousFor = For;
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

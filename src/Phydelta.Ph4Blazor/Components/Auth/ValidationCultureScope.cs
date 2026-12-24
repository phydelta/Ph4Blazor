using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Phydelta.Ph4Blazor.Localization;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Makes <see cref="DataAnnotationsValidator"/> write the messages of <see cref="Ph4ValidationMessages"/> in the
/// culture of a <see cref="Ph4Culture"/> (ADR-007). They are used in pairs around the validator: the one before
/// (<see cref="End"/> set to <see langword="false"/>) sets the culture when each validation starts, and the one after
/// removes it.
/// </summary>
/// <remarks>
/// The <see cref="EditContext"/> notifies subscribers in the order they subscribed, which is the render order of the
/// siblings. In a synchronous validation (<c>Validate</c>, the only one in .NET 10) the validator validates inside the
/// notification. Since .NET 11, <see cref="EditForm"/> (also in the Static SSR POST) uses <c>ValidateAsync</c>: the
/// validator only registers its work (<c>ValidationRequestedEventArgs.AddAsyncValidator</c>), and the
/// <see cref="EditContext"/> starts it after the notifications, in registration order. That is why each scope also
/// registers a synchronous step: the one before starts before the validator (which keeps the culture when it starts),
/// and the one after removes it.
/// </remarks>
internal sealed class ValidationCultureScope : ComponentBase, IDisposable
{
    private EditContext? _editContext;

    [CascadingParameter] private EditContext? CurrentEditContext { get; set; }

    [CascadingParameter(Name = Ph4Culture.CascadingValueName)] private CultureInfo? Culture { get; set; }

    /// <summary>The one after the validator: stops applying the culture.</summary>
    [Parameter] public bool End { get; set; }

    protected override void OnParametersSet()
    {
        if (ReferenceEquals(_editContext, CurrentEditContext))
        {
            return;
        }

        Unsubscribe();
        _editContext = CurrentEditContext;
        if (_editContext is not null)
        {
            _editContext.OnValidationRequested += OnValidationRequested;
            _editContext.OnFieldChanged += OnFieldChanged;
        }
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs e)
    {
        Apply();
#if NET11_0_OR_GREATER
        try
        {
            // Not async: the AsyncLocal change still applies in ValidateAsync for the validators registered later.
            e.AddAsyncValidator(_ =>
            {
                Apply();
                return Task.CompletedTask;
            });
        }
        catch (InvalidOperationException)
        {
            // Synchronous validation (Validate, obsolete in .NET 11): they already validate within the notice.
        }
#endif
    }

    private void OnFieldChanged(object? sender, FieldChangedEventArgs e) => Apply();

    // Synchronous method: the AsyncLocal change is kept for the next subscribers of the same notice.
    private void Apply() => Ph4ValidationMessages.Culture = End ? null : Culture;

    private void Unsubscribe()
    {
        if (_editContext is not null)
        {
            _editContext.OnValidationRequested -= OnValidationRequested;
            _editContext.OnFieldChanged -= OnFieldChanged;
        }
    }

    public void Dispose() => Unsubscribe();
}

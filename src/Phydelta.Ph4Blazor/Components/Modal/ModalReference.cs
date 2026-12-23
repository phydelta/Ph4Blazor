using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// An open modal from <see cref="ModalService"/>. The component shown receives it as a cascading value
/// (<c>[CascadingParameter] public ModalReference? Modal { get; set; }</c>) to close itself with a result.
/// </summary>
public sealed class ModalReference
{
    private readonly TaskCompletionSource<ModalResult> _result = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly ModalService? _service;

    internal ModalReference(
        ModalService? service,
        ModalOptions options,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type? componentType,
        IReadOnlyDictionary<string, object?>? parameters,
        RenderFragment<ModalReference>? content)
    {
        _service = service;
        Options = options;
        ComponentType = componentType;
        Parameters = parameters;
        Content = content;
    }

    /// <summary>Options it was opened with.</summary>
    public ModalOptions Options { get; }

    /// <summary>
    /// Result: completed when the modal has fully closed (after the exit animation), with what
    /// was passed to <see cref="Close(ModalResult)"/>, or canceled if the user closed it (close X, Escape, backdrop).
    /// </summary>
    public Task<ModalResult> Result => _result.Task;

    /// <summary>Whether closing it has already been requested (it may still be animating).</summary>
    public bool IsClosing => PendingResult is not null;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    internal Type? ComponentType { get; }

    internal IReadOnlyDictionary<string, object?>? Parameters { get; }

    internal RenderFragment<ModalReference>? Content { get; }

    /// <summary>What the <see cref="ModalHost"/> paints: starts as <see langword="false"/> so that the entry is animated.</summary>
    internal bool Visible { get; set; }

    /// <summary>Whether the <see cref="ModalHost"/> has already painted it and made it visible.</summary>
    internal bool Started { get; set; }

    internal ModalResult? PendingResult { get; private set; }

    /// <summary>Closes the modal as accepted, without data.</summary>
    public void Close() => Close(ModalResult.Ok());

    /// <summary>Closes the modal with <paramref name="result"/>.</summary>
    public void Close(ModalResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (PendingResult is not null || _result.Task.IsCompleted)
        {
            return;
        }

        PendingResult = result;
        Visible = false;
        _service?.NotifyChanged();
    }

    /// <summary>Closes the modal as canceled.</summary>
    public void Cancel() => Close(ModalResult.Cancel());

    internal void Complete(ModalResult? result = null) => _result.TrySetResult(result ?? PendingResult ?? ModalResult.Cancel());
}
